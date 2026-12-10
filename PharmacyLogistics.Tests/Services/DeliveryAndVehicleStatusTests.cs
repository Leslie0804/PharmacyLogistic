using PharmacyLogistics.DataStructures;
using PharmacyLogistics.Domain;
using PharmacyLogistics.Services;
using PharmacyLogistics.Tests.Domain;

namespace PharmacyLogistics.Tests.Services
{
    /// <summary>Estados del paquete y del vehículo, la entrega y sus reversiones con la pila de auditoría.</summary>
    public class DeliveryAndVehicleStatusTests
    {
        private static Order StandardOrder(long arrival) =>
            DispatchTestScenario.CreateOrder(arrival, ServiceLevel.Standard, StorageType.Ambient);

        private static DispatchService CreateService(Order[] orders, Vehicle[] fleet)
        {
            return new DispatchService(DispatchTestScenario.Create(orders, fleet));
        }

        private static Vehicle[] OneVehicle() => [Vehicle.CreateStandard("PHL-101", 100)];

        [Fact]
        public void Dispatch_PutsVehicleInRouteTowardsThePharmacy()
        {
            Vehicle[] fleet = OneVehicle();
            DispatchService service = CreateService([StandardOrder(1)], fleet);
            Assert.Equal((1, 1), (service.AvailableVehicleCount, service.VehicleCount));

            DispatchRecord record = service.DispatchNext();

            Assert.Equal(VehicleStatus.InRoute, fleet[0].Status);
            Assert.True(fleet[0].TryGetDestination(out DistributionNode? destination));
            Assert.Same(DispatchTestScenario.Pharmacy, destination);
            Assert.Equal((0, ShipmentStatus.InTransit), (service.AvailableVehicleCount, record.Status));
        }

        // Sin vehículos disponibles el pedido se queda en la cola con un aviso; no se pierde nada.
        [Fact]
        public void DispatchNext_AllVehiclesInRoute_OrderStaysInQueueWithWarning()
        {
            DispatchService service = CreateService([StandardOrder(1), StandardOrder(2)], OneVehicle());
            service.DispatchNext();

            var exception = Assert.Throws<DispatchException>(() => service.DispatchNext());

            Assert.Contains("no hay vehículos disponibles", exception.Message);
            Assert.Contains("sigue en la cola", exception.Message);
            Assert.Equal((1, 1), (service.PendingCount, service.AuditLogCount));
        }

        [Fact]
        public void MarkDelivered_PackageDelivered_AndVehicleAvailableAgain()
        {
            Vehicle[] fleet = OneVehicle();
            DispatchService service = CreateService([StandardOrder(1), StandardOrder(2)], fleet);
            service.DispatchNext();

            DispatchRecord record = service.MarkDelivered(" pl-000001 ");

            Assert.Equal(ShipmentStatus.Delivered, service.TrackShipment("PL-000001").Status);
            Assert.True(record.IsDelivered);
            Assert.Equal((VehicleStatus.Available, 0.0), (fleet[0].Status, fleet[0].CurrentLoadKg));
            Assert.False(fleet[0].TryGetDestination(out _));
            Assert.StartsWith("Entrega del pedido PED-0001", service.GetAuditLog()[0]);
            Assert.Equal("PHL-101", service.DispatchNext().Vehicle.Plate);
        }

        [Fact]
        public void MarkDelivered_InvalidCases_Throw()
        {
            DispatchService service = CreateService([StandardOrder(1), StandardOrder(2)], OneVehicle());
            service.DispatchNext();
            service.MarkDelivered("PL-000001");

            var twice = Assert.Throws<DispatchException>(() => service.MarkDelivered("PL-000001"));
            var notDispatched = Assert.Throws<DispatchException>(() => service.MarkDelivered("PL-000002"));

            Assert.Contains("ya se entregó", twice.Message);
            Assert.StartsWith("No se pudo marcar el pedido como entregado", notDispatched.Message);
            Assert.Equal(2, service.AuditLogCount);
        }

        // "Marcar como entregado" es reversible: el paquete vuelve a "En camino" y el vehículo a "En ruta".
        [Fact]
        public void UndoDelivery_ReturnsPackageToTransitAndVehicleToRoute()
        {
            Vehicle[] fleet = OneVehicle();
            DispatchService service = CreateService([StandardOrder(1)], fleet);
            DispatchRecord record = service.DispatchNext();
            service.MarkDelivered("PL-000001");

            string undone = service.UndoLast();

            Assert.StartsWith("Entrega del pedido PED-0001", undone);
            Assert.Equal((ShipmentStatus.InTransit, VehicleStatus.InRoute), (record.Status, fleet[0].Status));
            Assert.Equal(ShipmentStatus.InTransit, service.TrackShipment("PL-000001").Status);
        }

        // Revertir el despacho regresa el vehículo a "Disponible" y el paquete a "En almacén".
        [Fact]
        public void UndoDispatch_ReturnsVehicleToAvailableAndPackageToWarehouse()
        {
            Vehicle[] fleet = OneVehicle();
            DispatchService service = CreateService([StandardOrder(1)], fleet);
            service.DispatchNext();

            service.UndoLast();

            Assert.Equal(VehicleStatus.Available, fleet[0].Status);
            Assert.Equal(ShipmentStatus.InWarehouse, service.TrackShipment("PL-000001").Status);
            Assert.Equal((1, 1), (service.PendingCount, service.AvailableVehicleCount));
        }

        // Ciclo completo con la pila: despacho → entrega → despacho del siguiente en el mismo vehículo; se revierte
        // todo en orden inverso (LIFO) y cada estado vuelve a ser el anterior.
        [Fact]
        public void FullCycle_UndoInReverseOrder_RestoresEveryState()
        {
            Vehicle[] fleet = OneVehicle();
            DispatchService service = CreateService([StandardOrder(1), StandardOrder(2)], fleet);
            DispatchRecord first = service.DispatchNext();
            service.MarkDelivered(first.Package.TrackingNumber);
            service.DispatchNext();

            service.UndoLast();
            Assert.Equal((VehicleStatus.Available, ShipmentStatus.Delivered), (fleet[0].Status, first.Status));
            service.UndoLast();
            Assert.Equal((VehicleStatus.InRoute, ShipmentStatus.InTransit), (fleet[0].Status, first.Status));
            service.UndoLast();
            Assert.Equal(VehicleStatus.Available, fleet[0].Status);
            Assert.Equal((2, 0), (service.PendingCount, service.DispatchedCount));
        }

        // Registrar un pedido descuenta los lotes (FEFO) y revertirlo devuelve la existencia a sus lotes.
        [Fact]
        public void UndoRegister_ReturnsStockToItsBatches()
        {
            DispatchService service = CreateService([], OneVehicle());
            Medicine medicine = TestEntities.CreateStockedMedicine("MED-S", StorageType.Ambient, 4);
            var draft = new OrderDraft();
            draft.AddLine(medicine, 4);
            service.RegisterOrder(DispatchTestScenario.Pharmacy, ServiceLevel.Standard, draft);
            Assert.Equal(MedicineStatus.OutOfStock, medicine.StatusOn(SampleScenarioGenerator.ReferenceDate));

            service.UndoLast();

            Assert.Equal(4, medicine.TotalStock);
            Assert.Equal(MedicineStatus.Available, medicine.StatusOn(SampleScenarioGenerator.ReferenceDate));
        }

        // Pedido manual sin existencia suficiente: se rechaza completo y no se descuenta ningún renglón.
        [Fact]
        public void RegisterOrder_InsufficientStock_RejectsWholeOrder()
        {
            DispatchService service = CreateService([], OneVehicle());
            Medicine available = TestEntities.CreateStockedMedicine("MED-A", StorageType.Ambient, 10);
            Medicine scarce = TestEntities.CreateStockedMedicine("MED-B", StorageType.Ambient, 1);
            var draft = new OrderDraft();
            draft.AddLine(available, 2);
            draft.AddLine(scarce, 2);

            var exception = Assert.Throws<DispatchException>(
                () => service.RegisterOrder(DispatchTestScenario.Pharmacy, ServiceLevel.Standard, draft));

            Assert.Contains("no hay existencia vigente suficiente de MED-B", exception.Message);
            Assert.Equal((10, 1), (available.TotalStock, scarce.TotalStock));
            Assert.Equal((0, 0), (service.ReceivedCount, service.AuditLogCount));
        }

        [Fact]
        public void RegisterOrder_NonPharmacyNode_Throws()
        {
            DispatchService service = CreateService([], OneVehicle());
            DistributionNode warehouse = TestEntities.CreateNode("ALM-01", NodeType.Warehouse);

            Assert.Throws<DomainValidationException>(() => service.RegisterOrder(
                warehouse, ServiceLevel.Standard, DispatchTestScenario.CreateDraft(StorageType.Ambient)));
        }

        [Fact]
        public void ShipmentExporter_WritesDispatchedOrdersWithTheirStatus()
        {
            var store = new RecordingJsonFileStore();
            DispatchService service = CreateService([StandardOrder(1), StandardOrder(2)],
                [Vehicle.CreateStandard("PHL-101", 100), Vehicle.CreateStandard("PHL-103", 100)]);
            service.DispatchNext();
            service.DispatchNext();
            service.MarkDelivered("PL-000002");

            int exported = new ShipmentExporter(store).Export("despachados.json", service.GetDispatched());

            var rows = Assert.IsType<DispatchedShipmentRecord[]>(store.Content);
            Assert.Equal((2, "despachados.json"), (exported, store.FilePath));
            Assert.Equal(("PL-000001", "En camino"), (rows[0].TrackingNumber, rows[0].Status));
            Assert.Equal(("PL-000002", "Entregado"), (rows[1].TrackingNumber, rows[1].Status));
            Assert.Throws<ArgumentNullException>(() => new ShipmentExporter(store).Export("x.json", null!));
        }

        /// <summary>Doble de prueba: recuerda lo que se le pidió guardar.</summary>
        private sealed class RecordingJsonFileStore : IJsonFileStore
        {
            public string FilePath { get; private set; } = string.Empty;

            public object? Content { get; private set; }

            public T Load<T>(string filePath) => throw new NotSupportedException();

            public void Save<T>(string filePath, T content)
            {
                FilePath = filePath;
                Content = content;
            }
        }
    }
}
