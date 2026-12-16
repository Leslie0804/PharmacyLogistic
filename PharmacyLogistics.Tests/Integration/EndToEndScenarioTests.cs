using PharmacyLogistics.Algorithms;
using PharmacyLogistics.Domain;
using PharmacyLogistics.Services;
using PharmacyLogistics.Tests.Services;

namespace PharmacyLogistics.Tests.Integration
{
    /// <summary>
    /// Pruebas de integración: usan el escenario real (semilla 2026) y combinan varios servicios en un mismo flujo,
    /// como lo hace la interfaz. Las pruebas unitarias, en cambio, prueban una clase con datos pequeños propios.
    /// </summary>
    [Trait("Category", "Integration")]
    public class EndToEndScenarioTests
    {
        private const string Factory = "FAB-01";
        private const int DispatchCount = 20;

        // Las guías son consecutivas: el escenario trae PL-000001..PL-000080, así que el primer pedido nuevo
        // recibe la PL-000081.
        private const string NewTrackingNumber = "PL-000081";

        private readonly SampleScenario scenario = new SampleScenarioGenerator().Generate();

        [Fact]
        public void AllServices_ShareTheSameScenarioOfTheRequiredSize()
        {
            var catalog = new MedicineCatalog(scenario.Medicines, SampleScenarioGenerator.ReferenceDate);
            var routing = new RoutingService(scenario);
            var dispatch = new DispatchService(scenario);

            Assert.Equal((37, 37), (scenario.NodeCount, routing.NodeCount));
            Assert.Single(DistinctLabels(ConnectedComponents.Label(scenario.Nodes, scenario.Edges)));
            Assert.Equal((55, 55), (scenario.MedicineCount, catalog.Count));
            Assert.Equal(35, scenario.CountMedicines(StorageType.Ambient));
            Assert.Equal(15, scenario.CountMedicines(StorageType.Refrigerated));
            Assert.Equal(5, scenario.CountMedicines(StorageType.Controlled));
            Assert.Equal((80, 80, 8), (dispatch.PendingCount, scenario.PackageCount, scenario.VehicleCount));
        }

        // Así arranca la interfaz: cola vacía, 25 farmacias y toda la flota disponible; una farmacia hace un pedido
        // que recibe la guía siguiente a las del escenario, se despacha (vehículo en ruta) y se entrega.
        [Fact]
        public void ProgramStart_EmptyQueue_PharmacyOrderIsDispatchedAndDelivered()
        {
            DispatchService dispatch = DispatchService.CreateWithEmptyQueue(scenario);
            Assert.Equal((0, 0, 25), (dispatch.PendingCount, dispatch.ReceivedCount, scenario.Pharmacies.Length));
            Assert.Equal((8, 8), (dispatch.AvailableVehicleCount, dispatch.VehicleCount));

            var draft = new OrderDraft();
            draft.AddLine(FindStockedMedicine(), 1);
            Order order = dispatch.RegisterOrder(scenario.Pharmacies[24], ServiceLevel.Standard, draft);
            dispatch.ClassifyReceived();
            DispatchRecord record = dispatch.DispatchNext();

            Assert.Equal(("PED-0081", "FAR-25"), (order.Id, order.Pharmacy.Id));
            Assert.Equal(NewTrackingNumber, record.Package.TrackingNumber);
            Assert.Equal(7, dispatch.AvailableVehicleCount);
            dispatch.MarkDelivered(NewTrackingNumber);
            Assert.Equal((8, ShipmentStatus.Delivered), (dispatch.AvailableVehicleCount, record.Status));
        }

        // El archivo de ejemplo contiene 10 pedidos válidos. Importarlo de nuevo rechaza sus guías porque ya existen.
        [Fact]
        public void SampleJsonFile_ImportsAllOrders_AndPromotesRefrigeratedOrderToExpress()
        {
            DispatchService dispatch = DispatchService.CreateWithEmptyQueue(scenario);
            var catalog = new MedicineCatalog(scenario.Medicines, SampleScenarioGenerator.ReferenceDate);
            var importer = new OrderImportService(
                new JsonFileStore(), new OrderFileParser(catalog, scenario.Pharmacies), dispatch);

            OrderImportResult first = importer.Import(FindSampleOrdersFile());
            OrderImportResult second = importer.Import(FindSampleOrdersFile());

            Assert.Equal((10, 0), (first.AcceptedCount, first.RejectedCount));
            Assert.Empty(first.GetRejected());
            Assert.Equal((0, 10), (second.AcceptedCount, second.RejectedCount));
            Assert.Equal((10, 1), (dispatch.ReceivedCount, dispatch.AuditLogCount));
            Assert.Equal("PED-0090", dispatch.TrackShipment("PL-900010").Order.Id);
            Assert.Equal(ServiceLevel.Express, dispatch.TrackShipment("PL-900002").Order.ServiceLevel);
            Assert.Equal(DispatchPriority.Express, dispatch.TrackShipment("PL-900002").Order.DispatchPriority);
        }

        [Fact]
        public void TwentyOrderJsonFile_ImportsAllOrdersWithoutRejections()
        {
            DispatchService dispatch = DispatchService.CreateWithEmptyQueue(scenario);
            var catalog = new MedicineCatalog(scenario.Medicines, SampleScenarioGenerator.ReferenceDate);
            var importer = new OrderImportService(
                new JsonFileStore(), new OrderFileParser(catalog, scenario.Pharmacies), dispatch);

            OrderImportResult result = importer.Import(FindTwentyOrdersFile());

            Assert.Equal((20, 0), (result.AcceptedCount, result.RejectedCount));
            Assert.Empty(result.GetRejected());
            Assert.Equal(20, dispatch.ReceivedCount);
            Assert.Equal(20, dispatch.GetPackages().Length);
            for (int number = 1; number <= 20; number++)
            {
                ShipmentReport shipment = dispatch.TrackShipment($"PL-910{number:000}");
                Assert.True(shipment.IsAwaitingClassification);
            }
        }

        // Catálogo → pedido → buffer → cola de prioridad → vehículo, con el seguimiento por guía en cada etapa.
        [Fact]
        public void NewOrder_WithCatalogMedicine_IsTrackedThroughEveryStage()
        {
            var catalog = new MedicineCatalog(scenario.Medicines, SampleScenarioGenerator.ReferenceDate);
            var dispatch = new DispatchService(scenario);

            Order order = RegisterExpressOrder(dispatch, catalog.FindByCode(FindStockedMedicine().Code));
            ShipmentReport received = dispatch.TrackShipment(NewTrackingNumber);
            Assert.Equal((order.Id, true), (received.Order.Id, received.IsAwaitingClassification));

            dispatch.ClassifyReceived();
            Assert.Equal(ShipmentStatus.InWarehouse, dispatch.TrackShipment(NewTrackingNumber).Status);

            DispatchUntil(dispatch, order);
            ShipmentReport report = dispatch.TrackShipment(NewTrackingNumber.ToLowerInvariant());
            Assert.Equal(ShipmentStatus.InTransit, report.Status);
            Assert.True(report.TryGetVehicle(out Vehicle? vehicle));
            Assert.Equal(VehicleStatus.InRoute, vehicle.Status);
            Assert.True(vehicle.CurrentLoadKg >= report.Package.WeightKg);
        }

        // La cola de prioridad (despacho) y QuickSort por urgencia aplican la misma regla RN-08: los primeros
        // pedidos despachados tienen exactamente las urgencias de los primeros paquetes ordenados.
        [Fact]
        public void DispatchOrder_FollowsPriority_AndMatchesTheUrgencySort()
        {
            var dispatch = new DispatchService(scenario);
            var sorting = new PackageSortingService(scenario, new QuickSorter<Package>());
            var dispatchComparer = new OrderDispatchComparer();

            DispatchRecord[] records = DispatchSeveral(dispatch, DispatchCount);
            Package[] sorted = sorting.Sort(PackageSortCriterion.Urgency).GetPackages();

            for (int index = 0; index < records.Length; index++)
            {
                Assert.Equal(sorted[index].Urgency, records[index].Package.Urgency);
                if (index > 0)
                {
                    Assert.True(dispatchComparer.Compare(records[index - 1].Order, records[index].Order) > 0);
                }
            }
        }

        // La pila de auditoría revierte todo, en orden inverso, hasta dejar el estado inicial.
        [Fact]
        public void UndoingEveryOperation_RestoresTheInitialState()
        {
            var dispatch = new DispatchService(scenario);
            Medicine medicine = FindStockedMedicine();
            int initialStock = medicine.TotalStock;
            RegisterExpressOrder(dispatch, medicine);
            dispatch.ClassifyReceived();
            DispatchSeveral(dispatch, DispatchCount);
            Assert.Equal(DispatchCount * 2 + 2, dispatch.AuditLogCount);
            Assert.Equal(initialStock - 2, medicine.TotalStock);

            while (dispatch.AuditLogCount > 0)
            {
                dispatch.UndoLast();
            }

            Assert.Equal((0, 80, 0), (dispatch.ReceivedCount, dispatch.PendingCount, dispatch.DispatchedCount));
            Assert.False(dispatch.TryTrackShipment(NewTrackingNumber, out _));
            Assert.All(dispatch.GetFleet(), vehicle => Assert.Equal(VehicleStatus.Available, vehicle.Status));
            Assert.Equal(initialStock, medicine.TotalStock);
            Assert.Throws<DispatchException>(() => dispatch.UndoLast());
        }

        // Un medicamento dado de alta en el catálogo (ABB + tabla hash) se puede pedir; darlo de baja después
        // no afecta a los pedidos que ya lo tienen.
        [Fact]
        public void RegisteredMedicine_CanBeOrdered_AndRemovingItKeepsTheOrder()
        {
            var catalog = new MedicineCatalog(scenario.Medicines, SampleScenarioGenerator.ReferenceDate);
            var dispatch = new DispatchService(scenario);

            Medicine medicine = catalog.Register(CreateRegistration());
            Assert.Same(medicine, catalog.FindByCode(medicine.Code.ToLowerInvariant()));
            Assert.Contains(medicine, catalog.GetAlphabetical());

            Order order = RegisterExpressOrder(dispatch, medicine);
            catalog.Remove(medicine.Code);

            Assert.False(catalog.TryFindByCode(medicine.Code, out _));
            Assert.Equal(medicine.Code, order.GetLines()[0].Medicine.Code);
            Assert.Equal(order.Id, dispatch.TrackShipment(NewTrackingNumber).Order.Id);
        }

        // Despacho → ruta: hay ruta del almacén al destino de cada paquete despachado; si se cierran todos los
        // tramos del destino, el resultado es "sin ruta" (sin excepción) y al reabrirlos vuelve la misma ruta.
        [Fact]
        public void DispatchedPackage_HasARoute_AndClosingItsRoadsLeavesItUnreachable()
        {
            var dispatch = new DispatchService(scenario);
            var routing = new RoutingService(scenario);
            string destination = dispatch.DispatchNext().Package.Destination.Id;

            RoutePlan plan = routing.PlanRoute(Factory, destination);
            Assert.True(plan.IsReachable);
            Assert.Equal(destination, plan.GetNodes()[^1].Id);

            CloseEveryRoadOf(routing, destination);
            RoutePlan blocked = routing.PlanRoute(Factory, destination);
            Assert.False(blocked.IsReachable);
            Assert.Throws<RouteException>(() => blocked.TotalKm);

            routing.ReopenAllRoads();
            Assert.Equal(plan.TotalKm, routing.PlanRoute(Factory, destination).TotalKm);
        }

        [Fact]
        public void EveryNode_IsReachableFromTheWarehouse()
        {
            var routing = new RoutingService(scenario);

            foreach (DistributionNode node in routing.GetNodes())
            {
                RoutePlan plan = routing.PlanRoute(Factory, node.Id);
                Assert.True(plan.IsReachable, $"{node.Id} debería ser alcanzable.");
                Assert.Equal(node.Id, plan.Destination.Id);
            }
        }

        // Motor de benchmark de ordenamiento con QuickSort real, de punta a punta: resultados verificados y
        // cancelación a mitad (como el botón "Cancelar") que conserva lo ya medido.
        [Fact]
        public void SortBenchmark_SmallRun_IsVerified_AndCanBeCancelledMidway()
        {
            var settings = new SortBenchmarkSettings
            {
                Sizes = [500, 2_000],
                Repetitions = 2,
                JitWarmUpDuration = TimeSpan.Zero
            };

            using var neverCancels = new CancellingProgress<SortBenchmarkResult>(int.MaxValue);
            SortBenchmarkResult[] results = new SortBenchmark(settings, new QuickSorter<int>())
                .Run(neverCancels, CancellationToken.None);
            Assert.All(results, result => Assert.True(result.IsVerified));

            using var cancelling = new CancellingProgress<SortBenchmarkResult>(2);
            Assert.Throws<OperationCanceledException>(
                () => new SortBenchmark(settings, new QuickSorter<int>()).Run(cancelling, cancelling.Token));
            Assert.Equal(2, cancelling.ReportCount);
        }

        [Fact]
        public void SearchBenchmark_SmallRun_IsVerified_AndCanBeCancelledMidway()
        {
            var settings = new SearchBenchmarkSettings
            {
                Sizes = [500, 2_000],
                QueryCount = 200,
                Repetitions = 2,
                JitWarmUpDuration = TimeSpan.Zero
            };

            SearchBenchmarkResult[] results = new SearchBenchmark(settings).Run(CancellationToken.None);
            Assert.All(results, result => Assert.True(result.IsVerified));

            using var cancelling = new CancellingProgress<SearchBenchmarkResult>(4);
            Assert.Throws<OperationCanceledException>(
                () => new SearchBenchmark(settings).Run(cancelling, cancelling.Token));
            Assert.Equal(4, cancelling.ReportCount);
        }

        private Order RegisterExpressOrder(DispatchService dispatch, Medicine medicine)
        {
            var draft = new OrderDraft();
            draft.AddLine(medicine, 2);
            return dispatch.RegisterOrder(scenario.Pharmacies[0], ServiceLevel.Express, draft);
        }

        // El primer medicamento del escenario con al menos 2 piezas vigentes (algunos lotes vienen caducados).
        private Medicine FindStockedMedicine()
        {
            foreach (Medicine medicine in scenario.Medicines)
            {
                if (medicine.AvailableStockOn(SampleScenarioGenerator.ReferenceDate) >= 2)
                {
                    return medicine;
                }
            }

            throw new InvalidOperationException("El escenario no tiene medicamentos con existencia vigente.");
        }

        // Cada vehículo lleva un pedido por viaje (RN-09): los anteriores se entregan para liberar la flota;
        // el pedido buscado queda en camino.
        private static void DispatchUntil(DispatchService dispatch, Order order)
        {
            DispatchRecord record = dispatch.DispatchNext();
            while (record.Order.Id != order.Id)
            {
                dispatch.MarkDelivered(record.Package.TrackingNumber);
                record = dispatch.DispatchNext();
            }
        }

        private static DispatchRecord[] DispatchSeveral(DispatchService dispatch, int count)
        {
            var records = new DispatchRecord[count];
            for (int index = 0; index < count; index++)
            {
                records[index] = dispatch.DispatchNext();
                dispatch.MarkDelivered(records[index].Package.TrackingNumber);
            }

            return records;
        }

        private static void CloseEveryRoadOf(RoutingService routing, string nodeId)
        {
            foreach (RoadEdge road in routing.GetRoads())
            {
                if (road.From.Id == nodeId || road.To.Id == nodeId)
                {
                    routing.CloseRoad(road.From.Id, road.To.Id);
                }
            }
        }

        private static MedicineRegistration CreateRegistration()
        {
            return new MedicineRegistration
            {
                GenericName = "Medicamento de integración",
                StorageType = StorageType.Refrigerated,
                WeightKg = 0.25,
                Price = 99.50m,
                BatchExpirationDate = SampleScenarioGenerator.ReferenceDate.AddDays(180),
                BatchQuantity = 40
            };
        }

        // Sube desde la carpeta de compilación hasta la raíz del repositorio, donde está datos/pedidos.json.
        private static string FindSampleOrdersFile()
        {
            DirectoryInfo? folder = new(AppContext.BaseDirectory);
            while (folder is not null)
            {
                string candidate = Path.Combine(folder.FullName, "datos", "pedidos.json");
                if (File.Exists(candidate))
                {
                    return candidate;
                }

                folder = folder.Parent;
            }

            throw new FileNotFoundException("La prueba no encontró datos/pedidos.json en el repositorio.");
        }

        private static string FindTwentyOrdersFile()
        {
            DirectoryInfo? folder = new(AppContext.BaseDirectory);
            while (folder is not null)
            {
                string candidate = Path.Combine(folder.FullName, "docs", "pedidos-prueba-20.json");
                if (File.Exists(candidate))
                {
                    return candidate;
                }

                folder = folder.Parent;
            }

            throw new FileNotFoundException("La prueba no encontró docs/pedidos-prueba-20.json en el repositorio.");
        }

        private static int[] RejectedLines(OrderImportResult result)
        {
            ImportRejection[] rejected = result.GetRejected();
            var lines = new int[rejected.Length];
            for (int index = 0; index < rejected.Length; index++)
            {
                lines[index] = rejected[index].LineNumber;
            }

            return lines;
        }

        private static int[] DistinctLabels(int[] labels)
        {
            var distinct = new int[labels.Length];
            int count = 0;
            foreach (int label in labels)
            {
                if (Array.IndexOf(distinct, label, 0, count) < 0)
                {
                    distinct[count++] = label;
                }
            }

            return distinct[..count];
        }

        /// <summary>Cuenta los reportes y cancela el token al llegar al reporte indicado (como "Cancelar").</summary>
        private sealed class CancellingProgress<T>(int cancelAfter) : IProgress<T>, IDisposable
        {
            private readonly CancellationTokenSource cancellation = new();

            public CancellationToken Token => cancellation.Token;

            public int ReportCount { get; private set; }

            public void Report(T value)
            {
                ReportCount++;
                if (ReportCount == cancelAfter)
                {
                    cancellation.Cancel();
                }
            }

            public void Dispose() => cancellation.Dispose();
        }
    }
}
