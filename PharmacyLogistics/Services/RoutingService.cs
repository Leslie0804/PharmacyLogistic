using PharmacyLogistics.Algorithms;
using PharmacyLogistics.DataStructures;
using PharmacyLogistics.Domain;

namespace PharmacyLogistics.Services
{
    /// <summary>
    /// Planea rutas sobre la red logística con Dijkstra y administra el cierre de tramos (por ejemplo, por obras).
    /// La red es NO DIRIGIDA: cada tramo se puede recorrer en ambos sentidos y cerrarlo lo cierra en los dos.
    /// </summary>
    /// <remarks>
    /// Cada cálculo construye un grafo con todos los nodos y SOLO los tramos abiertos, así un tramo cerrado no
    /// existe para Dijkstra. Con 60 nodos y unos 110 tramos, reconstruirlo cuesta O(V + E) y es despreciable.
    /// </remarks>
    public sealed class RoutingService
    {
        /// <summary>
        /// [SUPUESTO] Velocidad promedio de reparto en ciudad, para estimar tiempos de la hoja de ruta.
        /// No proviene de datos reales: no considera tráfico, paradas ni tiempos de entrega.
        /// </summary>
        public const double AverageSpeedKmPerHour = 30;

        private readonly IHashFunction<string> idHash = new PolynomialStringHash();
        private readonly DistributionNode[] nodes;
        private readonly RoadEdge[] roads;
        private readonly IHashTable<string, DistributionNode> nodesById;
        private readonly IHashTable<string, RoadEdge> roadsByKey;
        private readonly IHashTable<string, RoadEdge> closedRoads;
        private readonly IShortestPathFinder<string> pathFinder;

        /// <summary>Indexa los nodos y tramos del escenario. Tiempo O(V + E), espacio O(V + E).</summary>
        /// <exception cref="ArgumentNullException">Si el escenario es nulo.</exception>
        public RoutingService(SampleScenario scenario)
        {
            if (scenario is null)
            {
                throw new ArgumentNullException(nameof(scenario), "El servicio de rutas necesita un escenario.");
            }

            nodes = scenario.Nodes;
            roads = scenario.Edges;
            nodesById = new ChainedHashTable<string, DistributionNode>(idHash);
            roadsByKey = new ChainedHashTable<string, RoadEdge>(idHash);
            closedRoads = new ChainedHashTable<string, RoadEdge>(idHash);
            pathFinder = new DijkstraShortestPathFinder<string>(idHash);
            IndexNetwork();
        }

        public int NodeCount => nodes.Length;

        public int RoadCount => roads.Length;

        public int ClosedRoadCount => closedRoads.Count;

        /// <summary>Convierte kilómetros a minutos con la velocidad promedio supuesta. Tiempo O(1).</summary>
        public static double ToMinutes(double kilometers) => kilometers / AverageSpeedKmPerHour * 60;

        /// <summary>
        /// Calcula la ruta más corta con los tramos abiertos. Un destino inalcanzable NO lanza excepción: devuelve
        /// un plan con <see cref="RoutePlan.IsReachable"/> = false. Tiempo O((V + E) log V), espacio O(V + E).
        /// </summary>
        /// <exception cref="RouteException">Si el origen o el destino no existen.</exception>
        public RoutePlan PlanRoute(string originId, string destinationId)
        {
            DistributionNode origin = GetNode(originId);
            DistributionNode destination = GetNode(destinationId);
            pathFinder.Compute(BuildOpenNetwork(), origin.Id);
            ShortestPathTraceStep<string>[] trace = pathFinder.GetTrace();
            if (!pathFinder.TryGetPath(destination.Id, out string[]? path))
            {
                return RoutePlan.Unreachable(origin, destination, trace);
            }

            return RoutePlan.Reachable(ToNodes(path), CreateLegs(path), trace);
        }

        /// <summary>Cierra un tramo en AMBOS sentidos. Tiempo O(1) promedio, espacio O(1).</summary>
        /// <exception cref="RouteException">Si el tramo no existe o ya estaba cerrado.</exception>
        public RoadEdge CloseRoad(string firstNodeId, string secondNodeId)
        {
            RoadEdge road = GetRoad(firstNodeId, secondNodeId, "cerrar el tramo");
            string key = KeyOf(road);
            if (closedRoads.ContainsKey(key))
            {
                throw new RouteException("cerrar el tramo", $"el tramo {Describe(road)} ya está cerrado");
            }

            closedRoads.Add(key, road);
            return road;
        }

        /// <summary>Reabre un tramo cerrado (en ambos sentidos). Tiempo O(1) promedio, espacio O(1).</summary>
        /// <exception cref="RouteException">Si el tramo no existe o no estaba cerrado.</exception>
        public RoadEdge ReopenRoad(string firstNodeId, string secondNodeId)
        {
            RoadEdge road = GetRoad(firstNodeId, secondNodeId, "reabrir el tramo");
            string key = KeyOf(road);
            if (!closedRoads.ContainsKey(key))
            {
                throw new RouteException("reabrir el tramo", $"el tramo {Describe(road)} no está cerrado");
            }

            closedRoads.Remove(key);
            return road;
        }

        /// <summary>Reabre todos los tramos cerrados y devuelve cuántos eran. Tiempo O(E), espacio O(1).</summary>
        public int ReopenAllRoads()
        {
            int reopened = 0;
            foreach (RoadEdge road in roads)
            {
                if (closedRoads.ContainsKey(KeyOf(road)))
                {
                    closedRoads.Remove(KeyOf(road));
                    reopened++;
                }
            }

            return reopened;
        }

        /// <summary>Indica si el tramo entre dos nodos está cerrado (sin importar el orden). Tiempo O(1).</summary>
        /// <exception cref="RouteException">Si el tramo no existe.</exception>
        public bool IsRoadClosed(string firstNodeId, string secondNodeId) =>
            closedRoads.ContainsKey(KeyOf(GetRoad(firstNodeId, secondNodeId, "consultar el tramo")));

        /// <summary>Tramos cerrados, en el orden de la red. Tiempo O(E), espacio O(c).</summary>
        public RoadEdge[] GetClosedRoads()
        {
            var closed = new RoadEdge[closedRoads.Count];
            int position = 0;
            foreach (RoadEdge road in roads)
            {
                if (closedRoads.ContainsKey(KeyOf(road)))
                {
                    closed[position++] = road;
                }
            }

            return closed;
        }

        /// <summary>Copia de los nodos de la red. Tiempo O(V), espacio O(V).</summary>
        public DistributionNode[] GetNodes() => (DistributionNode[])nodes.Clone();

        /// <summary>Copia de todos los tramos (abiertos y cerrados). Tiempo O(E), espacio O(E).</summary>
        public RoadEdge[] GetRoads() => (RoadEdge[])roads.Clone();

        /// <summary>Busca un nodo por su identificador (ignora mayúsculas y espacios). Tiempo O(1) promedio.</summary>
        /// <exception cref="ArgumentNullException">Si el identificador es nulo.</exception>
        /// <exception cref="RouteException">Si el nodo no existe.</exception>
        public DistributionNode GetNode(string nodeId)
        {
            if (!nodesById.TryGet(Normalize(nodeId), out DistributionNode? node))
            {
                throw new RouteException("buscar el nodo", $"no existe el nodo '{nodeId}' en la red");
            }

            return node;
        }

        private void IndexNetwork()
        {
            foreach (DistributionNode node in nodes)
            {
                nodesById.Add(node.Id, node);
            }

            foreach (RoadEdge road in roads)
            {
                roadsByKey.Add(KeyOf(road), road);
            }
        }

        // Grafo nuevo con todos los nodos y solo los tramos abiertos; AddEdge lo agrega en ambos sentidos.
        private AdjacencyListGraph<string> BuildOpenNetwork()
        {
            var graph = new AdjacencyListGraph<string>(idHash);
            foreach (DistributionNode node in nodes)
            {
                graph.AddVertex(node.Id);
            }

            foreach (RoadEdge road in roads)
            {
                if (!closedRoads.ContainsKey(KeyOf(road)))
                {
                    graph.AddEdge(road.From.Id, road.To.Id, road.DistanceKm);
                }
            }

            return graph;
        }

        private DistributionNode[] ToNodes(string[] path)
        {
            var routeNodes = new DistributionNode[path.Length];
            for (int index = 0; index < path.Length; index++)
            {
                routeNodes[index] = nodesById.Get(path[index]);
            }

            return routeNodes;
        }

        private RouteLeg[] CreateLegs(string[] path)
        {
            var legs = new RouteLeg[path.Length - 1];
            double cumulativeKm = 0;
            for (int index = 1; index < path.Length; index++)
            {
                RoadEdge road = roadsByKey.Get(KeyOf(path[index - 1], path[index]));
                cumulativeKm += road.DistanceKm;
                legs[index - 1] = new RouteLeg
                {
                    Number = index, From = nodesById.Get(path[index - 1]), To = nodesById.Get(path[index]),
                    DistanceKm = road.DistanceKm, CumulativeKm = cumulativeKm
                };
            }

            return legs;
        }

        private RoadEdge GetRoad(string firstNodeId, string secondNodeId, string operation)
        {
            DistributionNode first = GetNode(firstNodeId);
            DistributionNode second = GetNode(secondNodeId);
            if (!roadsByKey.TryGet(KeyOf(first.Id, second.Id), out RoadEdge? road))
            {
                throw new RouteException(operation, $"no existe un tramo directo entre {first.Id} y {second.Id}");
            }

            return road;
        }

        private static string KeyOf(RoadEdge road) => KeyOf(road.From.Id, road.To.Id);

        // Clave sin sentido: el identificador menor siempre va primero, así A|B y B|A son la misma clave.
        private static string KeyOf(string firstId, string secondId) =>
            string.CompareOrdinal(firstId, secondId) <= 0 ? $"{firstId}|{secondId}" : $"{secondId}|{firstId}";

        private static string Describe(RoadEdge road) => $"{road.From.Id} – {road.To.Id}";

        private static string Normalize(string nodeId)
        {
            if (nodeId is null)
            {
                throw new ArgumentNullException(nameof(nodeId), "El identificador del nodo no puede ser nulo.");
            }

            return nodeId.Trim().ToUpperInvariant();
        }
    }
}
