namespace PharmacyLogistics.DataStructures
{
    /// <summary>
    /// TDA Grafo ponderado no dirigido con pesos positivos. Implementación prevista: lista de adyacencia
    /// (Fase 5). Espacio O(V + E).
    /// </summary>
    /// <typeparam name="TVertex">Tipo de los vértices; no se admiten nulos ni repetidos.</typeparam>
    public interface IWeightedGraph<TVertex>
    {
        /// <summary>Número de vértices. Tiempo O(1), espacio O(1).</summary>
        int VertexCount { get; }

        /// <summary>Número de aristas no dirigidas. Tiempo O(1), espacio O(1).</summary>
        int EdgeCount { get; }

        /// <summary>Agrega un vértice sin aristas. Tiempo O(1) promedio, espacio O(1).</summary>
        /// <exception cref="DuplicateKeyException">Si el vértice ya existe.</exception>
        void AddVertex(TVertex vertex);

        /// <summary>
        /// Agrega una arista no dirigida entre dos vértices existentes. Tiempo O(1) promedio, espacio O(1).
        /// </summary>
        /// <exception cref="ItemNotFoundException">Si alguno de los vértices no existe.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Si el peso no es positivo.</exception>
        void AddEdge(TVertex from, TVertex to, double weight);

        /// <summary>Indica si el vértice existe. Tiempo O(1) promedio, espacio O(1).</summary>
        bool ContainsVertex(TVertex vertex);

        /// <summary>Copia de los vecinos del vértice. Tiempo O(grado), espacio O(grado).</summary>
        /// <exception cref="ItemNotFoundException">Si el vértice no existe.</exception>
        WeightedNeighbor<TVertex>[] GetNeighbors(TVertex vertex);

        /// <summary>Copia de todos los vértices en orden de alta. Tiempo O(V), espacio O(V).</summary>
        TVertex[] GetVertices();
    }
}
