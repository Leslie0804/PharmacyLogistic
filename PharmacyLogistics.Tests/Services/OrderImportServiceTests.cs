using PharmacyLogistics.DataStructures;
using PharmacyLogistics.Domain;
using PharmacyLogistics.Services;
using PharmacyLogistics.Tests.Domain;

namespace PharmacyLogistics.Tests.Services
{
    public class OrderImportServiceTests
    {
        private static readonly DateOnly ReferenceDate = SampleScenarioGenerator.ReferenceDate;

        private readonly DistributionNode pharmacy = TestEntities.CreatePharmacy("FAR-01");
        private readonly Medicine plenty = TestEntities.CreateStockedMedicine("MED-0001", StorageType.Ambient, 100);
        private readonly Medicine scarce = TestEntities.CreateStockedMedicine("MED-0002", StorageType.Ambient, 3);
        private readonly Medicine refrigerated = TestEntities.CreateStockedMedicine("MED-COLD", StorageType.Refrigerated, 10);

        private DispatchService CreateDispatch(IReceptionBuffer<Order> buffer)
        {
            SampleScenario scenario = DispatchTestScenario.Create([], DispatchTestScenario.CreateMixedFleet());
            return new DispatchService(scenario, buffer);
        }

        private OrderImportService CreateImporter(DispatchService dispatch, OrderImportFile file)
        {
            var catalog = new MedicineCatalog([plenty, scarce, refrigerated], ReferenceDate);
            return new OrderImportService(
                new InMemoryJsonFileStore(file), new OrderFileParser(catalog, [pharmacy]), dispatch);
        }

        private static OrderImportRecord Record(string tracking, string medicineCode = "MED-0001", int quantity = 1)
        {
            return new OrderImportRecord
            {
                PharmacyId = "FAR-01",
                ServiceLevel = "Estándar",
                TrackingNumber = tracking,
                Lines = [new OrderLineImportRecord { MedicineCode = medicineCode, Quantity = quantity }]
            };
        }

        private static OrderImportFile FileOf(params OrderImportRecord[] records) => new() { Orders = records };

        [Fact]
        public void Import_ValidFile_AllOrdersGoToReceptionBufferWithTheirTrackingNumbers()
        {
            DispatchService dispatch = CreateDispatch(new DynamicReceptionBuffer<Order>());

            OrderImportResult result = CreateImporter(dispatch, FileOf(Record("PL-900001"), Record("pl-900002 ")))
                .Import("pedidos.json");

            Assert.Equal((2, 0), (result.AcceptedCount, result.RejectedCount));
            Assert.Equal(2, dispatch.ReceivedCount);
            Assert.True(dispatch.TrackShipment("PL-900002").IsAwaitingClassification);
            Assert.Equal("Importación de 2 pedido(s) desde JSON", dispatch.GetAuditLog()[0]);
            Assert.Equal(98, plenty.TotalStock);
        }

        [Fact]
        public void Import_RefrigeratedMedicine_PromotesOrderToExpress()
        {
            DispatchService dispatch = CreateDispatch(new DynamicReceptionBuffer<Order>());
            OrderImportFile file = FileOf(Record("PL-COLD", "MED-COLD"));

            OrderImportResult result = CreateImporter(dispatch, file).Import("pedidos.json");
            Order order = Assert.Single(dispatch.GetReceived());

            Assert.Equal((1, 0), (result.AcceptedCount, result.RejectedCount));
            Assert.Equal(ServiceLevel.Express, order.ServiceLevel);
            Assert.Equal(DispatchPriority.Express, order.DispatchPriority);
        }

        // Una guía repetida dentro del archivo rechaza solo esa línea (y cualquier repetición posterior).
        [Fact]
        public void Import_DuplicateTrackingInFile_RejectsOnlyThatLine()
        {
            DispatchService dispatch = CreateDispatch(new DynamicReceptionBuffer<Order>());
            OrderImportFile file = FileOf(Record("PL-900001"), Record("PL-900002"), Record("pl-900001"));

            OrderImportResult result = CreateImporter(dispatch, file).Import("pedidos.json");

            ImportRejection rejection = Assert.Single(result.GetRejected());
            Assert.Equal((3, "PL-900001"), (rejection.LineNumber, rejection.TrackingNumber));
            Assert.Contains("se repite dentro del archivo (ya está en la línea 1)", rejection.Reason);
            Assert.Equal(2, dispatch.ReceivedCount);
        }

        // Una guía que ya existe en el sistema (de un registro anterior) también se rechaza sola.
        [Fact]
        public void Import_TrackingAlreadyRegistered_RejectsOnlyThatLine()
        {
            DispatchService dispatch = CreateDispatch(new DynamicReceptionBuffer<Order>());
            var draft = new OrderDraft();
            draft.AddLine(plenty, 1);
            dispatch.RegisterOrder(pharmacy, ServiceLevel.Standard, draft);

            OrderImportResult result = CreateImporter(dispatch, FileOf(Record("PL-000001"), Record("PL-900002")))
                .Import("pedidos.json");

            ImportRejection rejection = Assert.Single(result.GetRejected());
            Assert.Equal(1, rejection.LineNumber);
            Assert.Contains("la guía PL-000001 ya existe", rejection.Reason);
            Assert.Equal((1, 2), (result.AcceptedCount, dispatch.ReceivedCount));
        }

        // Caso límite: el archivo trae más pedidos de los que caben en un buffer estático; no se importa ninguno.
        [Fact]
        public void Import_MoreOrdersThanBufferCapacity_RejectsWholeFile()
        {
            DispatchService dispatch = CreateDispatch(new StaticReceptionBuffer<Order>(2));
            OrderImportFile file = FileOf(Record("PL-900001"), Record("PL-900002"), Record("PL-900003"));

            var exception = Assert.Throws<DispatchException>(
                () => CreateImporter(dispatch, file).Import("pedidos.json"));

            Assert.Contains("trae 3 pedido(s) y no caben", exception.Message);
            Assert.Contains("no se importó ninguno", exception.Message);
            Assert.Equal((0, 0), (dispatch.ReceivedCount, dispatch.AuditLogCount));
            Assert.Equal(100, plenty.TotalStock);
        }

        [Fact]
        public void Import_ExactlyBufferCapacity_IsAccepted()
        {
            DispatchService dispatch = CreateDispatch(new StaticReceptionBuffer<Order>(2));

            OrderImportResult result = CreateImporter(dispatch, FileOf(Record("PL-900001"), Record("PL-900002")))
                .Import("pedidos.json");

            Assert.Equal(2, result.AcceptedCount);
            Assert.False(dispatch.CanReceive(1));
        }

        // Sin existencia suficiente solo se rechaza esa línea; el pedido rechazado no descuenta nada.
        [Fact]
        public void Import_InsufficientStockLine_IsRejectedAloneWithoutTouchingStock()
        {
            DispatchService dispatch = CreateDispatch(new DynamicReceptionBuffer<Order>());
            OrderImportFile file = FileOf(Record("PL-900001", "MED-0002", 5), Record("PL-900002", "MED-0002", 2));

            OrderImportResult result = CreateImporter(dispatch, file).Import("pedidos.json");

            ImportRejection rejection = Assert.Single(result.GetRejected());
            Assert.Equal(1, rejection.LineNumber);
            Assert.Contains("se piden 5 y hay 3", rejection.Reason);
            Assert.Equal(1, scarce.TotalStock);
        }

        [Fact]
        public void Import_InvalidData_IsRejectedPerLineInLineOrder()
        {
            DispatchService dispatch = CreateDispatch(new DynamicReceptionBuffer<Order>());
            OrderImportRecord unknownPharmacy = Record("PL-900002");
            unknownPharmacy.PharmacyId = "FAR-99";
            OrderImportRecord badLevel = Record("PL-900004");
            badLevel.ServiceLevel = "Urgente";
            OrderImportFile file = FileOf(Record("PL-900001", "MED-0002", 9), unknownPharmacy,
                Record("PL-900003", "MED-9999"), badLevel, Record(""), Record("PL-900006", "MED-0001", 0),
                Record("PL-900007"));

            ImportRejection[] rejected = CreateImporter(dispatch, file).Import("pedidos.json").GetRejected();

            Assert.Equal(new[] { 1, 2, 3, 4, 5, 6 }, LineNumbers(rejected));
            Assert.Contains("no existe la farmacia 'FAR-99'", rejected[1].Reason);
            Assert.Contains("no existe el medicamento 'MED-9999'", rejected[2].Reason);
            Assert.Contains("nivel de servicio 'Urgente'", rejected[3].Reason);
            Assert.Contains("falta el número de guía", rejected[4].Reason);
            Assert.Equal(1, dispatch.ReceivedCount);
        }

        // La importación es una sola operación de la pila: revertirla quita todos sus pedidos, devuelve la
        // existencia y la numeración, y el siguiente pedido manual reutiliza PED-0001.
        [Fact]
        public void UndoImport_RemovesEveryImportedOrderAndRestoresStock()
        {
            DispatchService dispatch = CreateDispatch(new DynamicReceptionBuffer<Order>());
            CreateImporter(dispatch, FileOf(Record("PL-000001", "MED-0001", 4), Record("PL-900002", "MED-0002", 3)))
                .Import("pedidos.json");
            Assert.Equal(MedicineStatus.OutOfStock, scarce.StatusOn(ReferenceDate));

            dispatch.UndoLast();

            Assert.Equal((0, 0), (dispatch.ReceivedCount, dispatch.AuditLogCount));
            Assert.Equal((100, 3), (plenty.TotalStock, scarce.TotalStock));
            Assert.Equal(MedicineStatus.Available, scarce.StatusOn(ReferenceDate));
            Assert.False(dispatch.IsTrackingNumberInUse("PL-900002"));
        }

        // Si una importación ocupó PL-000001, el registro manual salta a la siguiente guía libre.
        [Fact]
        public void ManualRegistration_AfterImport_SkipsTrackingNumbersAlreadyUsed()
        {
            DispatchService dispatch = CreateDispatch(new DynamicReceptionBuffer<Order>());
            CreateImporter(dispatch, FileOf(Record("PL-000001"))).Import("pedidos.json");
            var draft = new OrderDraft();
            draft.AddLine(plenty, 1);

            Order order = dispatch.RegisterOrder(pharmacy, ServiceLevel.Express, draft);

            Assert.Equal("PED-0002", order.Id);
            Assert.Equal(order.Id, dispatch.TrackShipment("PL-000002").Order.Id);
        }

        [Fact]
        public void Import_FileWithoutOrdersList_Throws()
        {
            DispatchService dispatch = CreateDispatch(new DynamicReceptionBuffer<Order>());

            var exception = Assert.Throws<DispatchException>(
                () => CreateImporter(dispatch, new OrderImportFile { Orders = null! }).Import("pedidos.json"));
            Assert.Contains("\"pedidos\"", exception.Message);
        }

        [Fact]
        public void NullCollaborators_ThrowArgumentNullException()
        {
            DispatchService dispatch = CreateDispatch(new DynamicReceptionBuffer<Order>());
            var catalog = new MedicineCatalog([plenty], ReferenceDate);
            var parser = new OrderFileParser(catalog, [pharmacy]);

            Assert.Throws<ArgumentNullException>(() => new OrderImportService(null!, parser, dispatch));
            Assert.Throws<ArgumentNullException>(() => new OrderImportService(new JsonFileStore(), null!, dispatch));
            Assert.Throws<ArgumentNullException>(() => new OrderImportService(new JsonFileStore(), parser, null!));
            Assert.Throws<ArgumentNullException>(() => new OrderFileParser(null!, [pharmacy]));
            Assert.Throws<DomainValidationException>(
                () => new OrderFileParser(catalog, [TestEntities.CreateNode("ALM-01", NodeType.Warehouse)]));
            Assert.Throws<ArgumentNullException>(() => dispatch.ImportOrders(null!));
        }

        private static int[] LineNumbers(ImportRejection[] rejections)
        {
            var numbers = new int[rejections.Length];
            for (int index = 0; index < rejections.Length; index++)
            {
                numbers[index] = rejections[index].LineNumber;
            }

            return numbers;
        }

        /// <summary>Doble de prueba: devuelve el contenido dado sin leer el disco.</summary>
        private sealed class InMemoryJsonFileStore(OrderImportFile file) : IJsonFileStore
        {
            public T Load<T>(string filePath) => (T)(object)file;

            public void Save<T>(string filePath, T content) => throw new NotSupportedException();
        }
    }
}
