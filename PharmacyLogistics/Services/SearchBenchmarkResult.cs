namespace PharmacyLogistics.Services
{
    /// <summary>Resultado medido de una estructura con un tamaño de datos.</summary>
    public sealed class SearchBenchmarkResult
    {
        public required SearchStructureKind Structure { get; init; }

        /// <summary>Claves cargadas (n).</summary>
        public required int Size { get; init; }

        /// <summary>Búsquedas por repetición.</summary>
        public required int QueryCount { get; init; }

        /// <summary>Tiempo promedio de las búsquedas de una repetición, en milisegundos.</summary>
        public required double AverageMilliseconds { get; init; }

        /// <summary>Comparaciones de claves promedio por búsqueda.</summary>
        public required double AverageComparisonsPerSearch { get; init; }

        /// <summary>Complejidad teórica de una búsqueda, por ejemplo "O(log n)".</summary>
        public required string TheoreticalComplexity { get; init; }

        /// <summary>Dato de la estructura que explica el resultado (altura, cadena más larga…).</summary>
        public required string StructureDetail { get; init; }

        /// <summary>Indica si todas las búsquedas dieron el resultado esperado en todas las repeticiones.</summary>
        public required bool IsVerified { get; init; }

        /// <summary>Tiempo promedio por búsqueda, en microsegundos.</summary>
        public double AverageMicrosecondsPerSearch => AverageMilliseconds * 1_000 / QueryCount;
    }
}
