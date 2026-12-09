using System.Diagnostics.CodeAnalysis;
using PharmacyLogistics.DataStructures;

namespace PharmacyLogistics.Algorithms
{
    /// <summary>
    /// Contrato de un algoritmo de caminos mínimos desde un origen. Primero se ejecuta
    /// <see cref="Compute"/> y después se consultan distancias y caminos hacia cualquier destino.
    /// Implementación prevista: Dijkstra con min-heap propio y reconstrucción recursiva del camino (Fase 5).
    /// </summary>
    /// <typeparam name="TVertex">Tipo de los vértices del grafo.</typeparam>
    public interface IShortestPathFinder<TVertex>
    {
        /// <summary>
        /// Calcula las distancias mínimas desde el origen a todos los vértices.
        /// Dijkstra con heap binario: tiempo O((V + E) log V), espacio O(V).
        /// </summary>
        /// <exception cref="ArgumentNullException">Si el grafo es nulo.</exception>
        /// <exception cref="ItemNotFoundException">Si el origen no está en el grafo.</exception>
        void Compute(IWeightedGraph<TVertex> graph, TVertex source);

        /// <summary>Indica si existe ruta del origen al destino. Tiempo O(1) promedio, espacio O(1).</summary>
        /// <exception cref="InvalidOperationException">Si no se ha ejecutado <see cref="Compute"/>.</exception>
        bool IsReachable(TVertex target);

        /// <summary>Distancia mínima del origen al destino. Tiempo O(1) promedio, espacio O(1).</summary>
        /// <exception cref="ItemNotFoundException">Si el destino es inalcanzable.</exception>
        double GetDistance(TVertex target);

        /// <summary>
        /// Camino mínimo del origen al destino, incluidos ambos. Tiempo O(V), espacio O(V)
        /// (la reconstrucción recursiva usa una llamada por vértice del camino).
        /// </summary>
        /// <exception cref="ItemNotFoundException">Si el destino es inalcanzable.</exception>
        TVertex[] GetPath(TVertex target);

        /// <summary>Intenta obtener el camino mínimo; devuelve <c>false</c> si el destino es inalcanzable.</summary>
        bool TryGetPath(TVertex target, [MaybeNullWhen(false)] out TVertex[] path);

        /// <summary>
        /// Copia de la traza paso a paso del último cálculo (extracciones del heap y relajaciones).
        /// Tiempo O(V + E), espacio O(V + E).
        /// </summary>
        /// <exception cref="InvalidOperationException">Si no se ha ejecutado <see cref="Compute"/>.</exception>
        ShortestPathTraceStep<TVertex>[] GetTrace();
    }
}
