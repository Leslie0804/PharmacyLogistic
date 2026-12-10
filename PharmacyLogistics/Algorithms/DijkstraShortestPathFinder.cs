using System.Diagnostics.CodeAnalysis;
using PharmacyLogistics.DataStructures;

namespace PharmacyLogistics.Algorithms
{
    /// <summary>
    /// Algoritmo de Dijkstra con el min-heap propio (<see cref="BinaryHeapPriorityQueue{T}"/>) y reconstrucción
    /// RECURSIVA del camino. Calcula, desde un origen, la distancia mínima a cada vértice alcanzable de un grafo
    /// con pesos positivos y registra una traza paso a paso. Tiempo O((V + E) log V), espacio O(V + E).
    /// </summary>
    /// <remarks>
    /// Idea: el heap siempre entrega el vértice pendiente más cercano al origen. Como no hay pesos negativos,
    /// ningún camino posterior puede mejorarlo, así que su distancia queda DEFINITIVA ("settled"). Después se
    /// "relaja" cada arista hacia sus vecinos: si pasar por él acorta la distancia de un vecino, se actualiza la
    /// distancia, se recuerda el predecesor y se mete el vecino al heap.
    /// <para>
    /// Eliminación perezosa: en vez de cambiar la prioridad de una entrada que ya está en el heap (decrease-key,
    /// que con nuestro heap costaría O(n) para encontrarla), se inserta una entrada NUEVA con la distancia mejor.
    /// La vieja sigue en el heap; cuando sale, su vértice ya es definitivo y simplemente se descarta. Hay a lo
    /// más una entrada por relajación que mejora (≤ 2E), así que el heap mide O(E) y cada operación cuesta
    /// O(log E) = O(log V), porque E ≤ V².
    /// </para>
    /// Un vértice que nunca se alcanza no queda definitivo: es inalcanzable y se informa sin excepciones.
    /// </remarks>
    /// <typeparam name="TVertex">Tipo de los vértices.</typeparam>
    public sealed class DijkstraShortestPathFinder<TVertex> : IShortestPathFinder<TVertex>
    {
        private readonly IHashFunction<TVertex> hashFunction;
        private readonly LinkedSequence<ShortestPathTraceStep<TVertex>> trace = new();
        private IHashTable<TVertex, VertexState> states;
        private BinaryHeapPriorityQueue<HeapEntry> pendingEntries;
        private TVertex source = default!;
        private long nextSequence;
        private bool hasResult;

        /// <summary>Crea el buscador de rutas. Tiempo O(1), espacio O(1).</summary>
        /// <param name="hashFunction">Función hash de los vértices, para guardar el estado de cada uno.</param>
        /// <exception cref="ArgumentNullException">Si la función hash es nula.</exception>
        public DijkstraShortestPathFinder(IHashFunction<TVertex> hashFunction)
        {
            this.hashFunction = hashFunction ?? throw new ArgumentNullException(
                nameof(hashFunction), "Dijkstra necesita una función hash para los vértices.");
            states = new ChainedHashTable<TVertex, VertexState>(hashFunction);
            pendingEntries = new BinaryHeapPriorityQueue<HeapEntry>(new NearestFirstComparer());
        }

        /// <inheritdoc />
        /// <remarks>Cada llamada descarta el resultado y la traza anteriores.</remarks>
        public void Compute(IWeightedGraph<TVertex> graph, TVertex source)
        {
            // Se valida ANTES de borrar el resultado anterior: si el origen no existe, ese resultado se conserva.
            RequireValidStart(graph, source);
            StartNewRun(source);
            VertexState origin = StateOf(source);
            origin.Distance = 0;
            Push(origin);
            while (pendingEntries.TryDequeue(out HeapEntry entry))
            {
                ProcessEntry(graph, entry);
            }

            hasResult = true;
        }

        /// <inheritdoc />
        /// <exception cref="ArgumentNullException">Si el destino es nulo.</exception>
        public bool IsReachable(TVertex target) => TryGetSettledState(target, out _);

        /// <inheritdoc />
        /// <exception cref="InvalidOperationException">Si no se ha ejecutado <see cref="Compute"/>.</exception>
        public double GetDistance(TVertex target) => RequireSettledState(target, "obtener la distancia").Distance;

        /// <inheritdoc />
        /// <exception cref="InvalidOperationException">Si no se ha ejecutado <see cref="Compute"/>.</exception>
        public TVertex[] GetPath(TVertex target) => BuildPath(RequireSettledState(target, "obtener el camino"), 0);

        /// <inheritdoc />
        /// <exception cref="InvalidOperationException">Si no se ha ejecutado <see cref="Compute"/>.</exception>
        public bool TryGetPath(TVertex target, [MaybeNullWhen(false)] out TVertex[] path)
        {
            if (!TryGetSettledState(target, out VertexState? state))
            {
                path = null;
                return false;
            }

            path = BuildPath(state, 0);
            return true;
        }

        /// <inheritdoc />
        public ShortestPathTraceStep<TVertex>[] GetTrace()
        {
            RequireResult();
            return trace.ToArray();
        }

        private static void RequireValidStart(IWeightedGraph<TVertex> graph, TVertex source)
        {
            if (graph is null)
            {
                throw new ArgumentNullException(nameof(graph), "Dijkstra necesita un grafo.");
            }

            if (!graph.ContainsVertex(source))
            {
                throw new ItemNotFoundException($"calcular las rutas porque el origen '{source}' no está en el grafo");
            }
        }

        // Olvida el cálculo anterior: tabla de estados y heap nuevos, traza vacía (Clear libera sus nodos).
        private void StartNewRun(TVertex newSource)
        {
            source = newSource;
            states = new ChainedHashTable<TVertex, VertexState>(hashFunction);
            pendingEntries = new BinaryHeapPriorityQueue<HeapEntry>(new NearestFirstComparer());
            trace.Clear();
            nextSequence = 0;
            hasResult = false;
        }

        private void ProcessEntry(IWeightedGraph<TVertex> graph, HeapEntry entry)
        {
            VertexState current = entry.State;
            if (current.IsSettled)
            {
                // Entrada vieja (eliminación perezosa): ya salió antes otra entrada más corta de este vértice.
                RecordStep(ShortestPathTraceAction.DiscardStale, current, entry.Distance);
                return;
            }

            // Es la menor distancia pendiente y no hay pesos negativos: ningún otro camino puede mejorarla.
            current.IsSettled = true;
            RecordStep(ShortestPathTraceAction.Settle, current, current.Distance);
            foreach (WeightedNeighbor<TVertex> neighbor in graph.GetNeighbors(current.Vertex))
            {
                Relax(current, neighbor);
            }
        }

        // Relajar la arista current → vecino: ¿llegar al vecino pasando por current es más corto que lo conocido?
        private void Relax(VertexState current, WeightedNeighbor<TVertex> neighbor)
        {
            VertexState target = StateOf(neighbor.Vertex);
            double previousDistance = target.Distance;
            double candidateDistance = current.Distance + neighbor.Weight;
            ShortestPathTraceAction action = ClassifyRelaxation(target, candidateDistance);
            if (action == ShortestPathTraceAction.Improve)
            {
                target.Distance = candidateDistance;
                target.Predecessor = current;
                Push(target);
            }

            trace.Add(new ShortestPathTraceStep<TVertex>
            {
                StepNumber = trace.Count + 1, Action = action, Vertex = current.Vertex,
                VertexDistance = current.Distance, HeapSize = pendingEntries.Count, Neighbor = neighbor.Vertex,
                EdgeWeight = neighbor.Weight, PreviousDistance = previousDistance, CandidateDistance = candidateDistance
            });
        }

        private static ShortestPathTraceAction ClassifyRelaxation(VertexState target, double candidateDistance)
        {
            if (target.IsSettled)
            {
                return ShortestPathTraceAction.SkipSettled;
            }

            return candidateDistance < target.Distance
                ? ShortestPathTraceAction.Improve
                : ShortestPathTraceAction.KeepCurrent;
        }

        // El número de secuencia desempata distancias iguales por orden de llegada: el resultado es determinista.
        private void Push(VertexState state) =>
            pendingEntries.Enqueue(new HeapEntry(state, state.Distance, nextSequence++));

        private void RecordStep(ShortestPathTraceAction action, VertexState vertex, double distance)
        {
            trace.Add(new ShortestPathTraceStep<TVertex>
            {
                StepNumber = trace.Count + 1, Action = action, Vertex = vertex.Vertex,
                VertexDistance = distance, HeapSize = pendingEntries.Count
            });
        }

        // Estado del vértice; si es la primera vez que se ve, se crea con distancia infinita (aún no alcanzado).
        private VertexState StateOf(TVertex vertex)
        {
            if (!states.TryGet(vertex, out VertexState? state))
            {
                state = new VertexState(vertex);
                states.Add(vertex, state);
            }

            return state;
        }

        private bool TryGetSettledState(TVertex target, [MaybeNullWhen(false)] out VertexState state)
        {
            RequireResult();
            if (target is null)
            {
                throw new ArgumentNullException(nameof(target), "El destino no puede ser nulo.");
            }

            return states.TryGet(target, out state) && state.IsSettled;
        }

        private VertexState RequireSettledState(TVertex target, string operation)
        {
            if (!TryGetSettledState(target, out VertexState? state))
            {
                throw new ItemNotFoundException(
                    $"{operation} hasta '{target}' porque no hay ruta desde '{source}' (destino inalcanzable)");
            }

            return state;
        }

        private void RequireResult()
        {
            if (!hasResult)
            {
                throw new InvalidOperationException(
                    "Primero se deben calcular las rutas con Compute antes de consultar distancias, caminos o traza.");
            }
        }

        /// <summary>
        /// Reconstrucción RECURSIVA del camino. Para escribir el camino hasta <paramref name="state"/>, primero se
        /// construye el camino hasta su predecesor. Caso base: el origen, que no tiene predecesor; ahí ya se sabe
        /// cuántos vértices tiene el camino (los que vienen después + 1), así que se crea el arreglo del tamaño
        /// exacto. Al regresar de cada llamada, el vértice se escribe en su casilla, contando desde el final.
        /// Tiempo O(L), espacio O(L) por las L llamadas en la pila (L = vértices del camino ≤ V).
        /// </summary>
        private static TVertex[] BuildPath(VertexState state, int verticesAfter)
        {
            if (state.Predecessor is null)
            {
                var path = new TVertex[verticesAfter + 1];
                path[0] = state.Vertex;
                return path;
            }

            TVertex[] partialPath = BuildPath(state.Predecessor, verticesAfter + 1);
            partialPath[partialPath.Length - 1 - verticesAfter] = state.Vertex;
            return partialPath;
        }

        /// <summary>Lo que Dijkstra sabe de un vértice: mejor distancia, predecesor y si ya es definitiva.</summary>
        private sealed class VertexState
        {
            public VertexState(TVertex vertex)
            {
                Vertex = vertex;
            }

            public TVertex Vertex { get; }

            public double Distance { get; set; } = double.PositiveInfinity;

            // Vértice anterior en el mejor camino conocido; nulo solo en el origen (y en los no alcanzados).
            public VertexState? Predecessor { get; set; }

            public bool IsSettled { get; set; }
        }

        /// <summary>Entrada del heap: el vértice y la distancia con la que entró (puede quedar vieja).</summary>
        private readonly record struct HeapEntry(VertexState State, double Distance, long Sequence);

        /// <summary>
        /// Convierte nuestro heap de máxima prioridad en un MIN-heap: tiene más prioridad la entrada con MENOR
        /// distancia; si empatan, la que entró primero (menor secuencia).
        /// </summary>
        private sealed class NearestFirstComparer : IComparer<HeapEntry>
        {
            public int Compare(HeapEntry first, HeapEntry second)
            {
                int byDistance = second.Distance.CompareTo(first.Distance);
                return byDistance != 0 ? byDistance : second.Sequence.CompareTo(first.Sequence);
            }
        }
    }
}
