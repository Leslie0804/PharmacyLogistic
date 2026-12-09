using PharmacyLogistics.Domain;

namespace PharmacyLogistics.Services
{
    /// <summary>
    /// Genera el escenario de ejemplo completo de forma determinista: todos los generadores comparten un
    /// único <see cref="Random"/> con semilla fija 2026 y se llaman siempre en el mismo orden, así que
    /// cada ejecución produce exactamente los mismos datos.
    /// </summary>
    public sealed class SampleScenarioGenerator
    {
        public const int Seed = 2026;

        /// <summary>
        /// Fecha de referencia fija (inicio supuesto del proyecto): de ella se calculan las caducidades y es la
        /// fecha de surtido con la que se decide si un lote ya caducó, para que todo sea reproducible.
        /// </summary>
        public static readonly DateOnly ReferenceDate = new(2026, 11, 20);

        /// <summary>Genera el escenario. Tiempo O(V² + m + p), espacio O(V² + m + p).</summary>
        public SampleScenario Generate()
        {
            var random = new Random(Seed);
            var network = new LogisticsNetworkGenerator(random);
            DistributionNode[] nodes = network.CreateNodes();
            Medicine[] medicines = new MedicineCatalogGenerator(random, ReferenceDate).CreateCatalog();
            DistributionNode[] pharmacies = DistributionNode.SelectByType(nodes, NodeType.Pharmacy);
            Order[] orders = new PharmacyOrderGenerator(random).CreateOrders(pharmacies, medicines);
            return new SampleScenario
            {
                Nodes = nodes,
                Edges = network.CreateEdges(nodes),
                Medicines = medicines,
                Orders = orders,
                Packages = PharmacyOrderGenerator.CreatePackages(orders),
                Vehicles = new FleetGenerator(random).CreateFleet()
            };
        }
    }
}
