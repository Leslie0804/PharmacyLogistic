using PharmacyLogistics.Algorithms;
using PharmacyLogistics.Domain;
using PharmacyLogistics.Services;

namespace PharmacyLogistics
{
    // Parte común del formulario: crea los servicios con el escenario de ejemplo y ofrece RunUserAction. Cada
    // pestaña está en su propio archivo parcial: MainForm.Dispatch.cs, MainForm.Catalog.cs, MainForm.Routing.cs
    // y MainForm.Benchmarks.cs.
    public partial class MainForm : Form
    {
        // Se genera una sola vez al abrir el programa; las pestañas de las fases 3 a 6 lo reutilizan.
        private readonly SampleScenario scenario;
        private readonly DispatchService dispatchService;
        private readonly MedicineCatalog catalog;
        private readonly OrderImportService orderImportService;
        private readonly ShipmentExporter shipmentExporter;
        private readonly OrderExporter orderExporter;
        private readonly RoutingService routingService;
        private readonly PackageSortingService packageSortingService;
        private readonly OrderDraft orderDraft = new();

        /// <summary>
        /// Crea la ventana, genera el escenario de ejemplo (semilla 2026) y los servicios, y llena las cuatro pestañas.
        /// </summary>
        public MainForm()
        {
            InitializeComponent();
            scenario = new SampleScenarioGenerator().Generate();
            dispatchService = DispatchService.CreateWithEmptyQueue(scenario);
            catalog = new MedicineCatalog(scenario.Medicines, SampleScenarioGenerator.ReferenceDate);
            var jsonFileStore = new JsonFileStore();
            orderImportService = new OrderImportService(
                jsonFileStore, new OrderFileParser(catalog, scenario.Pharmacies), dispatchService);
            shipmentExporter = new ShipmentExporter(jsonFileStore);
            orderExporter = new OrderExporter(jsonFileStore);
            routingService = new RoutingService(scenario);
            packageSortingService = new PackageSortingService(scenario, new QuickSorter<Package>());
            ShowScenarioSummary();
            PrepareCatalogTab();
            PrepareRoutesTab();
            PrepareSortingTab();
            PreparePharmacyControls();
            RefreshCatalogView();
            RefreshDispatchView();
        }

        private void ShowScenarioSummary()
        {
            lblScenarioSummary.Text =
                $"Datos de ejemplo (semilla {SampleScenarioGenerator.Seed}): " +
                $"{scenario.NodeCount} nodos, {scenario.EdgeCount} tramos, " +
                $"{scenario.MedicineCount} medicamentos " +
                $"({scenario.CountMedicines(StorageType.Ambient)} ambiente, " +
                $"{scenario.CountMedicines(StorageType.Refrigerated)} refrigerados, " +
                $"{scenario.CountMedicines(StorageType.Controlled)} controlados), " +
                $"{scenario.Pharmacies.Length} farmacias, {scenario.OrderCount} pedidos, " +
                $"{scenario.PackageCount} paquetes, {scenario.VehicleCount} vehículos.";
        }

        // Único punto con try/catch: ejecuta la acción, refresca la vista y muestra el resultado. Los rechazos de
        // negocio se muestran como aviso en español; no detienen el programa.
        private void RunUserAction(Func<string> action, Action refreshView, Label statusLabel)
        {
            try
            {
                string message = action();
                refreshView();
                statusLabel.Text = message;
            }
            catch (Exception exception)
                when (exception is DispatchException or CatalogException or RouteException
                      or DomainValidationException or JsonFileException)
            {
                statusLabel.Text = exception.Message;
                MessageBox.Show(this, exception.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Para acciones que solo consultan: no hay nada que refrescar.
        private static void KeepCurrentView()
        {
        }

        // Si se cierra la ventana durante la animación o un benchmark, se cancelan; terminan sin tocar controles.
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            animationCancellation?.Cancel();
            benchmarkCancellation?.Cancel();
            base.OnFormClosing(e);
        }
    }
}
