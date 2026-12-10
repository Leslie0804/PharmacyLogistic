namespace PharmacyLogistics.Services
{
    /// <summary>Resultado medido del ordenamiento con un tamaño y un tipo de datos.</summary>
    public sealed class SortBenchmarkResult
    {
        public required string Algorithm { get; init; }

        /// <summary>Elementos ordenados (n).</summary>
        public required int Size { get; init; }

        public required SortDataKind DataKind { get; init; }

        /// <summary>Repeticiones medidas (sin contar el calentamiento).</summary>
        public required int Repetitions { get; init; }

        /// <summary>Mediana de los tiempos de las repeticiones, en milisegundos: el valor que se reporta.</summary>
        public required double MedianMilliseconds { get; init; }

        public required double AverageMilliseconds { get; init; }

        public required double MinimumMilliseconds { get; init; }

        public required double MaximumMilliseconds { get; init; }

        /// <summary>Comparaciones de una corrida (son las mismas en todas, porque los datos son idénticos).</summary>
        public required long Comparisons { get; init; }

        /// <summary>Intercambios de una corrida.</summary>
        public required long Swaps { get; init; }

        /// <summary>Complejidad teórica, por ejemplo "O(n log n)".</summary>
        public required string TheoreticalComplexity { get; init; }

        /// <summary>Indica si todas las corridas quedaron ordenadas y con los mismos elementos.</summary>
        public required bool IsVerified { get; init; }

        /// <summary>Valor de la función teórica n·log₂ n para este tamaño.</summary>
        public double NLogN => Size * Math.Log2(Size);

        /// <summary>Comparaciones divididas entre n·log₂ n: la constante oculta en la notación O.</summary>
        public double ComparisonsPerNLogN => Comparisons / NLogN;
    }
}
