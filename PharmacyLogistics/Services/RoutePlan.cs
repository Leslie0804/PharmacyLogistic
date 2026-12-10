using PharmacyLogistics.Algorithms;
using PharmacyLogistics.Domain;

namespace PharmacyLogistics.Services
{
    /// <summary>
    /// Resultado de planear una ruta: si existe, los nodos y la hoja de ruta; siempre, la traza de Dijkstra.
    /// Un destino inalcanzable es un resultado normal y explícito (<see cref="IsReachable"/> = false), no un error.
    /// </summary>
    public sealed class RoutePlan
    {
        private readonly DistributionNode[] nodes;
        private readonly RouteLeg[] legs;
        private readonly ShortestPathTraceStep<string>[] trace;

        private RoutePlan(DistributionNode[] nodes, RouteLeg[] legs, ShortestPathTraceStep<string>[] trace)
        {
            this.nodes = nodes ?? throw new ArgumentNullException(nameof(nodes), "La ruta necesita sus nodos.");
            this.legs = legs ?? throw new ArgumentNullException(nameof(legs), "La ruta necesita su hoja de ruta.");
            this.trace = trace ?? throw new ArgumentNullException(
                nameof(trace), "La ruta necesita la traza de Dijkstra.");
        }

        public required DistributionNode Origin { get; init; }

        public required DistributionNode Destination { get; init; }

        public bool IsReachable => nodes.Length > 0;

        /// <summary>Distancia total en kilómetros. Tiempo O(1), espacio O(1).</summary>
        /// <exception cref="RouteException">Si el destino es inalcanzable.</exception>
        public double TotalKm
        {
            get
            {
                RequireReachable("consultar la distancia total");
                return legs.Length == 0 ? 0 : legs[^1].CumulativeKm;
            }
        }

        /// <summary>Tiempo total estimado en minutos ([SUPUESTO] de velocidad promedio). Tiempo O(1).</summary>
        /// <exception cref="RouteException">Si el destino es inalcanzable.</exception>
        public double EstimatedMinutes => RoutingService.ToMinutes(TotalKm);

        /// <summary>Ruta encontrada: el primer nodo es el origen y el último el destino. Tiempo O(1).</summary>
        /// <exception cref="ArgumentNullException">Si algún arreglo es nulo.</exception>
        /// <exception cref="ArgumentException">Si la ruta no tiene nodos.</exception>
        public static RoutePlan Reachable(
            DistributionNode[] nodes, RouteLeg[] legs, ShortestPathTraceStep<string>[] trace)
        {
            return new RoutePlan(nodes, legs, trace) { Origin = FirstOf(nodes), Destination = nodes[^1] };
        }

        /// <summary>No existe ningún camino abierto entre el origen y el destino. Tiempo O(1).</summary>
        /// <exception cref="ArgumentNullException">Si el origen, el destino o la traza son nulos.</exception>
        public static RoutePlan Unreachable(
            DistributionNode origin, DistributionNode destination, ShortestPathTraceStep<string>[] trace)
        {
            return new RoutePlan([], [], trace)
            {
                Origin = origin ?? throw new ArgumentNullException(nameof(origin), "La ruta necesita un origen."),
                Destination = destination ?? throw new ArgumentNullException(
                    nameof(destination), "La ruta necesita un destino.")
            };
        }

        /// <summary>Copia de los nodos de la ruta (vacía si es inalcanzable). Tiempo O(L), espacio O(L).</summary>
        public DistributionNode[] GetNodes() => (DistributionNode[])nodes.Clone();

        /// <summary>Copia de la hoja de ruta, un renglón por tramo. Tiempo O(L), espacio O(L).</summary>
        public RouteLeg[] GetLegs() => (RouteLeg[])legs.Clone();

        /// <summary>Copia de la traza de Dijkstra. Tiempo O(V + E), espacio O(V + E).</summary>
        public ShortestPathTraceStep<string>[] GetTrace() => (ShortestPathTraceStep<string>[])trace.Clone();

        // Se llama después del constructor, que ya validó que el arreglo no es nulo.
        private static DistributionNode FirstOf(DistributionNode[] nodes)
        {
            if (nodes.Length == 0)
            {
                throw new ArgumentException("Una ruta alcanzable necesita al menos un nodo.", nameof(nodes));
            }

            return nodes[0];
        }

        private void RequireReachable(string operation)
        {
            if (!IsReachable)
            {
                throw new RouteException(operation,
                    $"no hay ruta disponible de {Origin.Id} a {Destination.Id} con los tramos abiertos");
            }
        }
    }
}
