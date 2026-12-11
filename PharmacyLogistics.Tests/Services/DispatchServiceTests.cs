using PharmacyLogistics.DataStructures;
using PharmacyLogistics.Domain;
using PharmacyLogistics.Services;

namespace PharmacyLogistics.Tests.Services
{
    public class DispatchServiceTests
    {
        private static Order StandardOrder(long arrival) =>
            DispatchTestScenario.CreateOrder(arrival, ServiceLevel.Standard, StorageType.Ambient);

        private static DispatchService CreateService(Order[] orders, IReceptionBuffer<Order> buffer)
        {
            SampleScenario scenario = DispatchTestScenario.Create(orders, DispatchTestScenario.CreateMixedFleet());
            return new DispatchService(scenario, buffer);
        }

        private static DispatchService CreateEmptyService(IReceptionBuffer<Order> buffer) => CreateService([], buffer);

        private static Order Register(DispatchService service, StorageType storageType)
        {
            return service.RegisterOrder(
                DispatchTestScenario.Pharmacy, ServiceLevel.Standard, DispatchTestScenario.CreateDraft(storageType));
        }

        // Así arranca el programa: la cola empieza vacía, pero la numeración sigue después de los pedidos del
        // escenario (aquí 2), así que el primer pedido nuevo es PED-0003 con la guía PL-000003.
        [Fact]
        public void CreateWithEmptyQueue_StartsEmpty_AndContinuesNumberingAfterScenario()
        {
            SampleScenario scenario = DispatchTestScenario.Create(
                [StandardOrder(1), StandardOrder(2)], DispatchTestScenario.CreateMixedFleet());

            DispatchService service = DispatchService.CreateWithEmptyQueue(scenario);

            Assert.Equal((0, 0, 0), (service.PendingCount, service.ReceivedCount, service.AuditLogCount));
            Assert.False(service.TryTrackShipment("PL-000001", out _));
            Assert.Throws<DispatchException>(() => service.DispatchNext());
            Order order = Register(service, StorageType.Ambient);
            Assert.Equal(("PED-0003", 3L), (order.Id, order.ArrivalSequence));
            Assert.True(service.TrackShipment("PL-000003").IsAwaitingClassification);
            Assert.Throws<ArgumentNullException>(() => DispatchService.CreateWithEmptyQueue(null!));
        }

        [Fact]
        public void Constructor_ScenarioOrdersStartInQueueByPriority_WithEmptyLog()
        {
            Order[] orders =
            [
                StandardOrder(1),
                DispatchTestScenario.CreateOrder(2, ServiceLevel.Express, StorageType.Ambient),
                StandardOrder(3)
            ];

            var service = CreateService(orders, new DynamicReceptionBuffer<Order>());

            Assert.Equal(3, service.PendingCount);
            Assert.Equal(0, service.ReceivedCount);
            Assert.Equal(0, service.AuditLogCount);
            Assert.Equal("PED-0002", service.GetPending()[0].Id);
        }

        [Fact]
        public void RegisterOrder_GoesToReceptionWithNextIdsAndIsLogged()
        {
            var service = CreateService([StandardOrder(1)], new DynamicReceptionBuffer<Order>());

            Order order = Register(service, StorageType.Ambient);

            Assert.Equal("PED-0002", order.Id);
            Assert.Equal(2, order.ArrivalSequence);
            Assert.Equal(1, service.ReceivedCount);
            Assert.Equal(1, service.PendingCount);
            Assert.Equal("Registro del pedido PED-0002 (Estándar)", service.GetAuditLog()[0]);
        }

        [Fact]
        public void RegisterOrder_RefrigeratedMedicine_PromotesServiceAndPriorityToExpress()
        {
            var service = CreateEmptyService(new DynamicReceptionBuffer<Order>());

            Order order = Register(service, StorageType.Refrigerated);

            Assert.Equal(ServiceLevel.Express, order.ServiceLevel);
            Assert.Equal(DispatchPriority.Express, order.DispatchPriority);
            Assert.Contains("Express", service.GetAuditLog()[0]);
        }

        [Fact]
        public void RegisterOrder_EmptyDraft_ThrowsAndChangesNothing()
        {
            var service = CreateEmptyService(new DynamicReceptionBuffer<Order>());

            var exception = Assert.Throws<DispatchException>(
                () => service.RegisterOrder(DispatchTestScenario.Pharmacy, ServiceLevel.Standard, new OrderDraft()));

            Assert.Contains("al menos un renglón", exception.Message);
            Assert.Equal(0, service.ReceivedCount);
            Assert.Equal(0, service.AuditLogCount);
        }

        [Fact]
        public void Overflow_RegisterWithStaticBufferFull_ThrowsAndChangesNothing()
        {
            var service = CreateEmptyService(new StaticReceptionBuffer<Order>(2));
            Register(service, StorageType.Ambient);
            Register(service, StorageType.Ambient);

            var exception = Assert.Throws<DispatchException>(() => Register(service, StorageType.Ambient));

            Assert.Contains("lleno", exception.Message);
            Assert.Equal(2, service.ReceivedCount);
            Assert.Equal(2, service.AuditLogCount);
            service.ClassifyReceived();
            Assert.Equal("PED-0003", Register(service, StorageType.Ambient).Id);
        }

        [Fact]
        public void ClassifyReceived_MovesAllToQueueByPriority()
        {
            var service = CreateService([StandardOrder(1)], new DynamicReceptionBuffer<Order>());
            Register(service, StorageType.Ambient);
            Order refrigerated = Register(service, StorageType.Refrigerated);

            int classified = service.ClassifyReceived();

            Assert.Equal(2, classified);
            Assert.Equal(0, service.ReceivedCount);
            Assert.Equal(3, service.PendingCount);
            Assert.Same(refrigerated, service.GetPending()[0]);
            Assert.Equal("Clasificación de 2 pedido(s) recibido(s)", service.GetAuditLog()[0]);
        }

        [Fact]
        public void ClassifyReceived_EmptyBuffer_Throws()
        {
            var service = CreateEmptyService(new DynamicReceptionBuffer<Order>());

            Assert.Throws<DispatchException>(() => service.ClassifyReceived());
            Assert.Equal(0, service.AuditLogCount);
        }

        [Fact]
        public void DispatchNext_LoadsHighestPriorityInFirstCompatibleVehicle()
        {
            Order express = DispatchTestScenario.CreateOrder(2, ServiceLevel.Express, StorageType.Ambient);
            var service = CreateService([StandardOrder(1), express], new DynamicReceptionBuffer<Order>());

            DispatchRecord record = service.DispatchNext();

            Assert.Same(express, record.Order);
            Assert.Equal("PHL-101", record.Vehicle.Plate);
            Assert.Equal(1, record.Vehicle.PackageCount);
            Assert.Equal(1, service.PendingCount);
            Assert.Equal(1, service.DispatchedCount);
        }

        [Fact]
        public void DispatchNext_ColdChain_SkipsStandardVehicle()
        {
            Order refrigerated = DispatchTestScenario.CreateOrder(1, ServiceLevel.Standard, StorageType.Refrigerated);
            var service = CreateService([refrigerated], new DynamicReceptionBuffer<Order>());

            DispatchRecord record = service.DispatchNext();

            Assert.Equal("PHL-102", record.Vehicle.Plate);
            Assert.True(record.Vehicle.IsRefrigerated);
        }

        [Fact]
        public void DispatchNext_NoCompatibleVehicle_OrderStaysInQueue()
        {
            Order refrigerated = DispatchTestScenario.CreateOrder(1, ServiceLevel.Standard, StorageType.Refrigerated);
            Vehicle[] standardOnly = [Vehicle.CreateStandard("PHL-101", 100)];
            var service = new DispatchService(DispatchTestScenario.Create([refrigerated], standardOnly));

            var exception = Assert.Throws<DispatchException>(() => service.DispatchNext());

            Assert.Contains("sigue en la cola", exception.Message);
            Assert.Equal(1, service.PendingCount);
            Assert.Equal(0, service.AuditLogCount);
            Assert.Equal(0, standardOnly[0].PackageCount);
        }

        [Fact]
        public void DispatchNext_ExceedsCapacity_OrderStaysInQueue()
        {
            Vehicle[] tinyFleet = [Vehicle.CreateStandard("PHL-101", 0.5)];
            var service = new DispatchService(DispatchTestScenario.Create([StandardOrder(1)], tinyFleet));

            Assert.Throws<DispatchException>(() => service.DispatchNext());
            Assert.Equal(1, service.PendingCount);
        }

        [Fact]
        public void DispatchNext_EmptyQueue_Throws()
        {
            var service = CreateEmptyService(new DynamicReceptionBuffer<Order>());

            var exception = Assert.Throws<DispatchException>(() => service.DispatchNext());
            Assert.Contains("vacía", exception.Message);
        }

        [Fact]
        public void UndoLast_Register_RemovesFromBufferAndReusesId()
        {
            var service = CreateEmptyService(new DynamicReceptionBuffer<Order>());
            Register(service, StorageType.Ambient);
            Register(service, StorageType.Ambient);

            string undone = service.UndoLast();

            Assert.Equal("Registro del pedido PED-0002 (Estándar)", undone);
            Assert.Equal(1, service.ReceivedCount);
            Assert.Equal("PED-0001", service.GetReceived()[0].Id);
            Assert.Equal("PED-0002", Register(service, StorageType.Ambient).Id);
        }

        [Fact]
        public void UndoLast_Classify_ReturnsOrdersToBufferInArrivalOrder()
        {
            var service = CreateService([StandardOrder(1)], new DynamicReceptionBuffer<Order>());
            Register(service, StorageType.Ambient);
            Register(service, StorageType.Refrigerated);
            service.ClassifyReceived();

            service.UndoLast();

            Order[] received = service.GetReceived();
            Assert.Equal(new[] { "PED-0002", "PED-0003" }, new[] { received[0].Id, received[1].Id });
            Assert.Equal(1, service.PendingCount);
            Assert.Equal(2, service.AuditLogCount);
        }

        [Fact]
        public void Overflow_UndoClassifyWithoutSpaceInBuffer_ThrowsAndChangesNothing()
        {
            var buffer = new StaticReceptionBuffer<Order>(2);
            var service = CreateEmptyService(buffer);
            Register(service, StorageType.Ambient);
            Register(service, StorageType.Ambient);
            service.ClassifyReceived();
            // Otro canal de recepción que comparte el buffer ocupa un lugar: ya no caben los 2 pedidos.
            buffer.Receive(StandardOrder(99));

            var exception = Assert.Throws<DispatchException>(() => service.UndoLast());

            Assert.Contains("no tiene espacio para 2", exception.Message);
            Assert.Equal(2, service.PendingCount);
            Assert.Equal(1, service.ReceivedCount);
            Assert.Equal(3, service.AuditLogCount);
        }

        [Fact]
        public void UndoLast_Dispatch_UnloadsVehicleAndReturnsOrderToQueue()
        {
            Order express = DispatchTestScenario.CreateOrder(2, ServiceLevel.Express, StorageType.Ambient);
            var service = CreateService([StandardOrder(1), express], new DynamicReceptionBuffer<Order>());
            DispatchRecord record = service.DispatchNext();

            service.UndoLast();

            Assert.Equal(0, record.Vehicle.PackageCount);
            Assert.Equal(0, record.Vehicle.CurrentLoadKg);
            Assert.Equal(0, service.DispatchedCount);
            Assert.Same(express, service.GetPending()[0]);
        }

        [Fact]
        public void UndoLast_EmptyLog_Throws()
        {
            var service = CreateEmptyService(new DynamicReceptionBuffer<Order>());

            var exception = Assert.Throws<DispatchException>(() => service.UndoLast());
            Assert.Contains("bitácora", exception.Message);
        }

        [Fact]
        public void FullCycle_RegisterClassifyDispatch_UndoAllRestoresInitialState()
        {
            var service = CreateService([StandardOrder(1)], new DynamicReceptionBuffer<Order>());
            Register(service, StorageType.Refrigerated);
            service.ClassifyReceived();
            service.DispatchNext();

            Assert.Equal("Despacho del pedido PED-0002 en el vehículo PHL-102", service.GetAuditLog()[0]);
            service.UndoLast();
            service.UndoLast();
            service.UndoLast();

            Assert.Equal(0, service.AuditLogCount);
            Assert.Equal(0, service.ReceivedCount);
            Assert.Equal(1, service.PendingCount);
            Assert.Equal(0, service.DispatchedCount);
        }

        [Fact]
        public void SampleScenario_All80OrdersDispatchInPriorityOrder()
        {
            var service = new DispatchService(new SampleScenarioGenerator().Generate());
            var comparer = new OrderDispatchComparer();
            Order? previous = null;

            // Cada vehículo lleva un solo pedido por viaje (RN-09): se entrega antes de despachar el siguiente.
            while (service.PendingCount > 0)
            {
                DispatchRecord record = service.DispatchNext();
                service.MarkDelivered(record.Package.TrackingNumber);
                Order current = record.Order;
                Assert.True(previous is null || comparer.Compare(previous, current) > 0);
                previous = current;
            }

            Assert.Equal(80, service.DispatchedCount);
        }
    }
}
