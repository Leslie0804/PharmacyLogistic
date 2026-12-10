namespace PharmacyLogistics.DataStructures
{
    /// <summary>
    /// Grafo ponderado NO DIRIGIDO representado con listas de adyacencia propias: cada vértice tiene una lista
    /// enlazada de sus vecinos con el peso de la arista. Espacio O(V + E).
    /// </summary>
    /// <remarks>
    /// Representación en memoria:
    /// <list type="bullet">
    /// <item><c>vertices[i]</c> guarda el vértice número i (en orden de alta) y <c>adjacency[i]</c> su lista.</item>
    /// <item>Una tabla hash traduce cada vértice a su número i en O(1) promedio, sin recorrer el arreglo.</item>
    /// <item>Cada nodo de la lista guarda el NÚMERO del vecino, el peso y la referencia al siguiente nodo.</item>
    /// </list>
    /// Invariante de grafo no dirigido: cada arista {u, v} aparece DOS veces, una en la lista de u (hacia v) y
    /// otra en la de v (hacia u), con el mismo peso; <see cref="EdgeCount"/> la cuenta una sola vez.
    /// No se admiten lazos (u = v) ni aristas repetidas entre el mismo par, y los pesos son positivos y finitos.
    /// </remarks>
    /// <typeparam name="TVertex">Tipo de los vértices; no se admiten nulos ni repetidos.</typeparam>
    public sealed class AdjacencyListGraph<TVertex> : IWeightedGraph<TVertex>
    {
        private const int DefaultCapacity = 16;
        private const string StructureDescription = "el grafo";

        private readonly IHashTable<TVertex, int> indexByVertex;
        private TVertex[] vertices;
        private AdjacencyList[] adjacency;

        /// <summary>Crea un grafo vacío. Tiempo O(1), espacio O(1).</summary>
        /// <param name="hashFunction">Función hash de los vértices, para el índice vértice → número.</param>
        /// <exception cref="ArgumentNullException">Si la función hash es nula.</exception>
        public AdjacencyListGraph(IHashFunction<TVertex> hashFunction)
        {
            if (hashFunction is null)
            {
                throw new ArgumentNullException(nameof(hashFunction), "El grafo necesita una función hash.");
            }

            indexByVertex = new ChainedHashTable<TVertex, int>(hashFunction);
            vertices = new TVertex[DefaultCapacity];
            adjacency = new AdjacencyList[DefaultCapacity];
        }

        /// <inheritdoc />
        public int VertexCount => indexByVertex.Count;

        /// <inheritdoc />
        public int EdgeCount { get; private set; }

        /// <inheritdoc />
        /// <exception cref="ArgumentNullException">Si el vértice es nulo.</exception>
        public void AddVertex(TVertex vertex)
        {
            RequireVertex(vertex);
            if (indexByVertex.ContainsKey(vertex))
            {
                throw new DuplicateKeyException($"{vertex}", StructureDescription);
            }

            if (VertexCount == vertices.Length)
            {
                Grow();
            }

            int index = VertexCount;
            vertices[index] = vertex;
            adjacency[index] = new AdjacencyList();
            indexByVertex.Add(vertex, index);
        }

        /// <inheritdoc />
        /// <remarks>
        /// Por ser no dirigido, la arista se agrega en AMBOS sentidos: from → to y to → from.
        /// Tiempo O(grado) por la verificación de arista repetida (el grado es pequeño en una red vial).
        /// </remarks>
        /// <exception cref="ArgumentNullException">Si algún vértice es nulo.</exception>
        /// <exception cref="ArgumentException">Si ambos extremos son el mismo vértice (lazo).</exception>
        /// <exception cref="DuplicateKeyException">Si ya existe una arista entre esos vértices.</exception>
        public void AddEdge(TVertex from, TVertex to, double weight)
        {
            RequireWeight(weight);
            int fromIndex = IndexOf(from, "agregar la arista");
            int toIndex = IndexOf(to, "agregar la arista");
            if (fromIndex == toIndex)
            {
                throw new ArgumentException($"No se puede agregar una arista del vértice '{from}' consigo mismo.",
                    nameof(to));
            }

            if (adjacency[fromIndex].Contains(toIndex))
            {
                throw new DuplicateKeyException($"{from} – {to}", StructureDescription);
            }

            adjacency[fromIndex].Append(toIndex, weight);
            adjacency[toIndex].Append(fromIndex, weight);
            EdgeCount++;
        }

        /// <inheritdoc />
        /// <exception cref="ArgumentNullException">Si el vértice es nulo.</exception>
        public bool ContainsVertex(TVertex vertex)
        {
            RequireVertex(vertex);
            return indexByVertex.ContainsKey(vertex);
        }

        /// <inheritdoc />
        /// <remarks>Los vecinos salen en el orden en que se agregaron sus aristas.</remarks>
        /// <exception cref="ArgumentNullException">Si el vértice es nulo.</exception>
        public WeightedNeighbor<TVertex>[] GetNeighbors(TVertex vertex)
        {
            AdjacencyList list = adjacency[IndexOf(vertex, "obtener los vecinos")];
            var neighbors = new WeightedNeighbor<TVertex>[list.Count];
            int position = 0;
            for (AdjacencyNode? node = list.Head; node is not null; node = node.Next)
            {
                neighbors[position++] = new WeightedNeighbor<TVertex>(vertices[node.NeighborIndex], node.Weight);
            }

            return neighbors;
        }

        /// <inheritdoc />
        public TVertex[] GetVertices()
        {
            var copy = new TVertex[VertexCount];
            for (int index = 0; index < copy.Length; index++)
            {
                copy[index] = vertices[index];
            }

            return copy;
        }

        private int IndexOf(TVertex vertex, string operation)
        {
            RequireVertex(vertex);
            if (!indexByVertex.TryGet(vertex, out int index))
            {
                throw new ItemNotFoundException($"{operation} porque el vértice '{vertex}' no existe en el grafo");
            }

            return index;
        }

        // Duplica la capacidad copiando a mano los dos arreglos paralelos (vértices y listas). Tiempo O(V).
        private void Grow()
        {
            int newCapacity = vertices.Length * 2;
            var newVertices = new TVertex[newCapacity];
            var newAdjacency = new AdjacencyList[newCapacity];
            for (int index = 0; index < VertexCount; index++)
            {
                newVertices[index] = vertices[index];
                newAdjacency[index] = adjacency[index];
            }

            vertices = newVertices;
            adjacency = newAdjacency;
        }

        private static void RequireVertex(TVertex vertex)
        {
            if (vertex is null)
            {
                throw new ArgumentNullException(nameof(vertex), "El grafo no admite vértices nulos.");
            }
        }

        // !(peso > 0) también atrapa NaN, porque cualquier comparación con NaN es falsa.
        private static void RequireWeight(double weight)
        {
            if (!(weight > 0) || double.IsInfinity(weight))
            {
                throw new ArgumentOutOfRangeException(
                    nameof(weight), weight, "El peso de la arista debe ser un número positivo y finito.");
            }
        }

        /// <summary>Lista enlazada simple de vecinos con referencias a la cabeza y a la cola.</summary>
        private sealed class AdjacencyList
        {
            public AdjacencyNode? Head { get; private set; }

            public int Count { get; private set; }

            private AdjacencyNode? tail;

            // Se agrega por la cola (O(1) gracias a "tail") para conservar el orden de alta de las aristas.
            public void Append(int neighborIndex, double weight)
            {
                var node = new AdjacencyNode(neighborIndex, weight);
                if (tail is null)
                {
                    Head = node;
                }
                else
                {
                    tail.Next = node;
                }

                tail = node;
                Count++;
            }

            public bool Contains(int neighborIndex)
            {
                for (AdjacencyNode? node = Head; node is not null; node = node.Next)
                {
                    if (node.NeighborIndex == neighborIndex)
                    {
                        return true;
                    }
                }

                return false;
            }
        }

        /// <summary>Nodo de una lista de adyacencia: número del vecino, peso de la arista y siguiente nodo.</summary>
        private sealed class AdjacencyNode
        {
            public AdjacencyNode(int neighborIndex, double weight)
            {
                NeighborIndex = neighborIndex;
                Weight = weight;
            }

            public int NeighborIndex { get; }

            public double Weight { get; }

            public AdjacencyNode? Next { get; set; }
        }
    }
}
