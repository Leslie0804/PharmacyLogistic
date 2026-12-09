using PharmacyLogistics.DataStructures;
using PharmacyLogistics.Domain;

namespace PharmacyLogistics.Services
{
    /// <summary>
    /// Genera la red logística de ejemplo con la jerarquía Fábrica → Almacén → Farmacia: 2 fábricas, 5 almacenes
    /// por fábrica (10) y 25 farmacias repartidas en 5 zonas de una ciudad ficticia (centro, norte, sur, oriente y
    /// poniente), con códigos postales de Monterrey (64000–64999). Es conexa por construcción.
    /// </summary>
    /// <remarks>
    /// Posiciones en el arreglo de nodos: 0..1 = fábricas, 2..11 = almacenes (ALM-01..10), 12..36 = farmacias
    /// (FAR-01..05 centro, 06..10 norte, 11..15 sur, 16..20 oriente y 21..25 poniente).
    /// La Fábrica Norte surte a ALM-01..05 (poniente, norte y centro) y la Fábrica Sur a ALM-06..10 (centro, sur y
    /// oriente). Cada zona tiene 2 almacenes; los del centro (ALM-05 y ALM-06) unen las redes de las dos fábricas.
    /// Los nodos de cada zona se colocan en un patrón fijo alrededor de su centro, con una variación pequeña, para que
    /// el mapa sea legible y ningún nodo quede encimado.
    /// </remarks>
    public sealed class LogisticsNetworkGenerator
    {
        public const int FactoryCount = 2;
        public const int WarehousesPerFactory = 5;
        public const int WarehouseCount = FactoryCount * WarehousesPerFactory;
        public const int ZoneCount = 5;
        public const int PharmaciesPerZone = 5;
        public const int PharmacyCount = ZoneCount * PharmaciesPerZone;
        public const int NodeCount = FactoryCount + WarehouseCount + PharmacyCount;
        public const int MinimumPostalCode = 64000;
        public const int MaximumPostalCode = 64999;

        private const int FirstWarehouseIndex = FactoryCount;
        private const int FirstPharmacyIndex = FactoryCount + WarehouseCount;
        private const int PostalCodesPerZone = 200;
        private const double KilometersPerMapUnit = 0.03;
        private const double MinimumRoadKm = 0.1;
        private const double JitterAmplitude = 10;
        private const int DistanceDecimals = 1;
        private const int NoNode = -1;

        // Orden de las zonas = orden de las farmacias (FAR-01..05 en el centro, FAR-06..10 en el norte, …).
        private static readonly CityZone[] Zones =
        [
            new("Centro", 500, 400, 64000),
            new("Norte", 500, 150, 64200),
            new("Sur", 500, 650, 64600),
            new("Oriente", 800, 400, 64400),
            new("Poniente", 200, 400, 64800)
        ];

        // Zona (índice en Zones) de cada almacén ALM-01..10; los 5 primeros pertenecen a la Fábrica Norte.
        private static readonly int[] WarehouseZones = [4, 4, 1, 1, 0, 0, 2, 2, 3, 3];

        // Zonas cuyos almacenes se unen entre sí: el centro con cada zona y el anillo exterior.
        private static readonly ZoneLink[] ZoneLinks =
        [
            new(0, 1), new(0, 2), new(0, 3), new(0, 4),
            new(1, 3), new(3, 2), new(2, 4), new(4, 1)
        ];

        private static readonly FactorySite[] Factories =
        [
            new("Fábrica Norte", 130, 90, 64390),
            new("Fábrica Sur", 870, 710, 64790)
        ];

        // Patrón de cada zona: farmacias en las cuatro esquinas y abajo al centro; los almacenes en medio.
        private static readonly MapOffset[] PharmacyOffsets =
            [new(-90, -65), new(90, -65), new(-90, 65), new(90, 65), new(0, 80)];

        private static readonly MapOffset[] WarehouseOffsets = [new(-40, 0), new(40, 0)];

        private readonly Random random;

        /// <summary>Crea el generador con la fuente aleatoria del escenario (semilla fija). Tiempo O(1).</summary>
        /// <exception cref="ArgumentNullException">Si la fuente aleatoria es nula.</exception>
        public LogisticsNetworkGenerator(Random random)
        {
            this.random = random ?? throw new ArgumentNullException(
                nameof(random), "El generador de la red necesita una fuente de números aleatorios.");
        }

        /// <summary>Crea los 37 nodos de la red. Tiempo O(V), espacio O(V).</summary>
        public DistributionNode[] CreateNodes()
        {
            var nodes = new DistributionNode[NodeCount];
            for (int factory = 0; factory < FactoryCount; factory++)
            {
                nodes[factory] = CreateFactory(factory);
            }

            for (int warehouse = 0; warehouse < WarehouseCount; warehouse++)
            {
                nodes[FirstWarehouseIndex + warehouse] = CreateWarehouse(warehouse);
            }

            for (int pharmacy = 0; pharmacy < PharmacyCount; pharmacy++)
            {
                nodes[FirstPharmacyIndex + pharmacy] = CreatePharmacy(pharmacy);
            }

            return nodes;
        }

        /// <summary>
        /// Crea los tramos viales: cada fábrica con sus almacenes, los dos almacenes de cada zona entre sí, los
        /// almacenes del centro con los de cada zona y el anillo exterior, y cada farmacia con el almacén más cercano
        /// de su zona y con su farmacia vecina más cercana. Tiempo O(V²), espacio O(V²) por la matriz de control.
        /// </summary>
        /// <exception cref="ArgumentNullException">Si los nodos son nulos.</exception>
        public RoadEdge[] CreateEdges(DistributionNode[] nodes)
        {
            var network = new RoadNetwork(nodes ?? throw new ArgumentNullException(
                nameof(nodes), "Se necesitan los nodos para crear los tramos."));
            ConnectFactories(network);
            ConnectZoneWarehouses(network);
            ConnectZones(network);
            ConnectPharmacies(network);
            return network.ToArray();
        }

        private static void ConnectFactories(RoadNetwork network)
        {
            for (int warehouse = 0; warehouse < WarehouseCount; warehouse++)
            {
                network.Connect(warehouse / WarehousesPerFactory, FirstWarehouseIndex + warehouse);
            }
        }

        private static void ConnectZoneWarehouses(RoadNetwork network)
        {
            for (int zone = 0; zone < ZoneCount; zone++)
            {
                int[] warehouses = WarehousesOf(zone);
                network.Connect(warehouses[0], warehouses[^1]);
            }
        }

        // Une cada par de zonas por el par de almacenes más cercano entre ellas.
        private static void ConnectZones(RoadNetwork network)
        {
            foreach (ZoneLink link in ZoneLinks)
            {
                int bestFrom = NoNode;
                int bestTo = NoNode;
                foreach (int from in WarehousesOf(link.FirstZone))
                {
                    int to = network.FindNearest(from, WarehousesOf(link.SecondZone));
                    if (bestFrom == NoNode || network.DistanceKm(from, to) < network.DistanceKm(bestFrom, bestTo))
                    {
                        (bestFrom, bestTo) = (from, to);
                    }
                }

                network.Connect(bestFrom, bestTo);
            }
        }

        private static void ConnectPharmacies(RoadNetwork network)
        {
            for (int pharmacy = 0; pharmacy < PharmacyCount; pharmacy++)
            {
                int zone = pharmacy / PharmaciesPerZone;
                int node = FirstPharmacyIndex + pharmacy;
                network.Connect(node, network.FindNearest(node, WarehousesOf(zone)));
                network.Connect(node, network.FindNearest(node, PharmaciesOf(zone)));
            }
        }

        private static int[] WarehousesOf(int zone)
        {
            var warehouses = new int[WarehouseOffsets.Length];
            int count = 0;
            for (int warehouse = 0; warehouse < WarehouseCount; warehouse++)
            {
                if (WarehouseZones[warehouse] == zone)
                {
                    warehouses[count++] = FirstWarehouseIndex + warehouse;
                }
            }

            return warehouses;
        }

        private static int[] PharmaciesOf(int zone)
        {
            var pharmacies = new int[PharmaciesPerZone];
            for (int position = 0; position < PharmaciesPerZone; position++)
            {
                pharmacies[position] = FirstPharmacyIndex + zone * PharmaciesPerZone + position;
            }

            return pharmacies;
        }

        private DistributionNode CreateFactory(int factory)
        {
            FactorySite site = Factories[factory];
            return CreateNode(new NodeSpecification(
                $"FAB-{factory + 1:00}", site.Name, NodeType.Factory, site.PostalCode, site.X, site.Y));
        }

        // Los dos almacenes de una zona quedan a la izquierda y a la derecha de su centro.
        private DistributionNode CreateWarehouse(int warehouse)
        {
            CityZone zone = Zones[WarehouseZones[warehouse]];
            int positionInZone = warehouse % WarehouseOffsets.Length;
            MapOffset offset = WarehouseOffsets[positionInZone];
            return CreateNode(new NodeSpecification(
                $"ALM-{warehouse + 1:00}", $"Almacén {zone.Name} {positionInZone + 1}", NodeType.Warehouse,
                NextPostalCode(zone), zone.CenterX + offset.X, zone.CenterY + offset.Y));
        }

        private DistributionNode CreatePharmacy(int pharmacy)
        {
            CityZone zone = Zones[pharmacy / PharmaciesPerZone];
            int positionInZone = pharmacy % PharmaciesPerZone;
            MapOffset offset = PharmacyOffsets[positionInZone];
            return CreateNode(new NodeSpecification(
                $"FAR-{pharmacy + 1:00}", $"Farmacia {zone.Name} {positionInZone + 1}", NodeType.Pharmacy,
                NextPostalCode(zone), zone.CenterX + offset.X, zone.CenterY + offset.Y));
        }

        private DistributionNode CreateNode(NodeSpecification specification)
        {
            return new DistributionNode
            {
                Id = specification.Id,
                Name = specification.Name,
                NodeType = specification.NodeType,
                PostalCode = specification.PostalCode.ToString("00000"),
                X = Math.Round(specification.X + Jitter(), DistanceDecimals),
                Y = Math.Round(specification.Y + Jitter(), DistanceDecimals)
            };
        }

        private int NextPostalCode(CityZone zone) => zone.BasePostalCode + random.Next(PostalCodesPerZone);

        private double Jitter() => (random.NextDouble() * 2 - 1) * JitterAmplitude;

        private readonly record struct CityZone(string Name, double CenterX, double CenterY, int BasePostalCode);

        private readonly record struct FactorySite(string Name, double X, double Y, int PostalCode);

        private readonly record struct ZoneLink(int FirstZone, int SecondZone);

        private readonly record struct MapOffset(double X, double Y);

        private readonly record struct NodeSpecification(
            string Id, string Name, NodeType NodeType, int PostalCode, double X, double Y);

        /// <summary>Acumula tramos sin repetir pares de nodos.</summary>
        private sealed class RoadNetwork
        {
            private readonly DistributionNode[] nodes;
            private readonly bool[,] connected;
            private readonly LinkedSequence<RoadEdge> edges = new();

            public RoadNetwork(DistributionNode[] nodes)
            {
                this.nodes = nodes;
                connected = new bool[nodes.Length, nodes.Length];
            }

            public void Connect(int first, int second)
            {
                if (first == second || connected[first, second])
                {
                    return;
                }

                connected[first, second] = true;
                connected[second, first] = true;
                edges.Add(new RoadEdge(nodes[first], nodes[second], DistanceKm(first, second)));
            }

            // Busca, entre los candidatos, el nodo más cercano distinto de "origin".
            public int FindNearest(int origin, int[] candidates)
            {
                int nearest = NoNode;
                foreach (int candidate in candidates)
                {
                    bool isCloser = nearest == NoNode || DistanceKm(origin, candidate) < DistanceKm(origin, nearest);
                    if (candidate != origin && isCloser)
                    {
                        nearest = candidate;
                    }
                }

                return nearest;
            }

            public RoadEdge[] ToArray() => edges.ToArray();

            public double DistanceKm(int first, int second)
            {
                double deltaX = nodes[first].X - nodes[second].X;
                double deltaY = nodes[first].Y - nodes[second].Y;
                double kilometers = Math.Sqrt(deltaX * deltaX + deltaY * deltaY) * KilometersPerMapUnit;
                return Math.Max(MinimumRoadKm, Math.Round(kilometers, DistanceDecimals));
            }
        }
    }
}
