using PharmacyLogistics.Domain;

namespace PharmacyLogistics.Services
{
    /// <summary>
    /// Escenario logístico de ejemplo ya generado: red, catálogo, pedidos, paquetes y flota.
    /// Guarda copias de los arreglos y entrega copias, para que nadie modifique el escenario desde fuera.
    /// Mientras no existan las estructuras propias de las fases 3 a 5, los datos viven en arreglos T[].
    /// </summary>
    public sealed class SampleScenario
    {
        private readonly DistributionNode[] nodes = [];
        private readonly RoadEdge[] edges = [];
        private readonly Medicine[] medicines = [];
        private readonly Order[] orders = [];
        private readonly Package[] packages = [];
        private readonly Vehicle[] vehicles = [];

        public required DistributionNode[] Nodes { get => CopyOf(nodes); init => nodes = CopyOf(value); }

        public required RoadEdge[] Edges { get => CopyOf(edges); init => edges = CopyOf(value); }

        public required Medicine[] Medicines { get => CopyOf(medicines); init => medicines = CopyOf(value); }

        public required Order[] Orders { get => CopyOf(orders); init => orders = CopyOf(value); }

        public required Package[] Packages { get => CopyOf(packages); init => packages = CopyOf(value); }

        public required Vehicle[] Vehicles { get => CopyOf(vehicles); init => vehicles = CopyOf(value); }

        public int NodeCount => nodes.Length;

        public int EdgeCount => edges.Length;

        public int MedicineCount => medicines.Length;

        public int OrderCount => orders.Length;

        public int PackageCount => packages.Length;

        public int VehicleCount => vehicles.Length;

        /// <summary>Farmacias de la red (son las que hacen los pedidos). Tiempo O(V), espacio O(V).</summary>
        public DistributionNode[] Pharmacies => DistributionNode.SelectByType(nodes, NodeType.Pharmacy);

        /// <summary>Cuenta los nodos de un tipo. Tiempo O(V), espacio O(1).</summary>
        public int CountNodes(NodeType nodeType)
        {
            int count = 0;
            foreach (DistributionNode node in nodes)
            {
                count += node.NodeType == nodeType ? 1 : 0;
            }

            return count;
        }

        /// <summary>Cuenta los medicamentos de un tipo de almacenamiento. Tiempo O(m), espacio O(1).</summary>
        public int CountMedicines(StorageType storageType)
        {
            int count = 0;
            foreach (Medicine medicine in medicines)
            {
                count += medicine.StorageType == storageType ? 1 : 0;
            }

            return count;
        }

        private static T[] CopyOf<T>(T[] source)
        {
            if (source is null)
            {
                throw new ArgumentNullException(nameof(source), "El escenario de ejemplo no admite arreglos nulos.");
            }

            return (T[])source.Clone();
        }
    }
}
