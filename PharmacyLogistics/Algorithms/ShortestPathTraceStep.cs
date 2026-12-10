using System.Diagnostics.CodeAnalysis;

namespace PharmacyLogistics.Algorithms
{
    /// <summary>
    /// Un renglón de la traza de Dijkstra. Los pasos de relajación (<see cref="IsRelaxation"/>) traen además el
    /// vecino, el peso de la arista y las distancias anterior y candidata; en los demás pasos esos números valen NaN.
    /// </summary>
    /// <typeparam name="TVertex">Tipo de los vértices.</typeparam>
    public sealed class ShortestPathTraceStep<TVertex>
    {
        private readonly TVertex neighbor = default!;
        private readonly bool hasNeighbor;

        /// <summary>Número del paso, empezando en 1.</summary>
        public required int StepNumber { get; init; }

        public required ShortestPathTraceAction Action { get; init; }

        /// <summary>Vértice que se está procesando (el extraído del heap).</summary>
        public required TVertex Vertex { get; init; }

        /// <summary>Distancia del vértice procesado en ese momento.</summary>
        public required double VertexDistance { get; init; }

        /// <summary>Entradas que quedan en el heap después del paso.</summary>
        public required int HeapSize { get; init; }

        /// <summary>Vecino evaluado. Solo existe en las relajaciones.</summary>
        /// <exception cref="InvalidOperationException">Si el paso no es una relajación.</exception>
        public TVertex Neighbor
        {
            get => hasNeighbor
                ? neighbor
                : throw new InvalidOperationException($"El paso {StepNumber} de la traza no evalúa ningún vecino.");
            init
            {
                neighbor = value;
                hasNeighbor = true;
            }
        }

        /// <summary>Peso de la arista hacia el vecino (NaN si no es relajación).</summary>
        public double EdgeWeight { get; init; } = double.NaN;

        /// <summary>Distancia del vecino antes del paso; puede ser infinito (NaN si no es relajación).</summary>
        public double PreviousDistance { get; init; } = double.NaN;

        /// <summary>Distancia del vecino pasando por el vértice actual (NaN si no es relajación).</summary>
        public double CandidateDistance { get; init; } = double.NaN;

        public bool IsRelaxation => hasNeighbor;

        /// <summary>Obtiene el vecino si el paso es una relajación. Tiempo O(1), espacio O(1).</summary>
        public bool TryGetNeighbor([MaybeNullWhen(false)] out TVertex evaluatedNeighbor)
        {
            evaluatedNeighbor = neighbor;
            return hasNeighbor;
        }
    }
}
