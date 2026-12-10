namespace PharmacyLogistics.Services
{
    /// <summary>Parámetros del benchmark de ordenamiento. Por omisión, los valores de la guía del proyecto.</summary>
    public sealed class SortBenchmarkSettings
    {
        /// <summary>Número de elementos que se ordenan en cada medición.</summary>
        public int[] Sizes { get; init; } = [10_000, 50_000, 100_000];

        /// <summary>
        /// Repeticiones medidas por tamaño y tipo de datos (además de una de calentamiento que no cuenta). Se reporta
        /// la mediana: un tiempo atípico (por ejemplo, otro programa usando el procesador) no la mueve.
        /// </summary>
        public int Repetitions { get; init; } = 5;

        /// <summary>
        /// Tiempo que se ordena un arreglo pequeño antes de empezar, para que .NET termine de optimizar el código.
        /// Las pruebas funcionales, que no miden tiempos, usan cero.
        /// </summary>
        public TimeSpan JitWarmUpDuration { get; init; } = TimeSpan.FromSeconds(1);

        /// <summary>Semilla fija para que todas las ejecuciones usen los mismos datos.</summary>
        public int Seed { get; init; } = 12345;

        /// <summary>Nombre del algoritmo que se muestra en los resultados.</summary>
        public string AlgorithmName { get; init; } = "QuickSort (mediana de tres)";
    }
}
