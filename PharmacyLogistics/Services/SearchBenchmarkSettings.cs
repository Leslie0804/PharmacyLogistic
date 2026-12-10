namespace PharmacyLogistics.Services
{
    /// <summary>Parámetros del benchmark de búsqueda. Por omisión, los valores de la guía del proyecto.</summary>
    public sealed class SearchBenchmarkSettings
    {
        /// <summary>Número de claves cargadas en cada estructura.</summary>
        public int[] Sizes { get; init; } = [10_000, 50_000, 100_000];

        /// <summary>
        /// Búsquedas por repetición: la mitad son claves existentes y la mitad inexistentes. Con 10,000 la corrida
        /// de calentamiento alcanza a que el JIT optimice el código y el tiempo medido supera al ruido del reloj.
        /// </summary>
        public int QueryCount { get; init; } = 10_000;

        /// <summary>Repeticiones medidas (además de una corrida de calentamiento que no cuenta).</summary>
        public int Repetitions { get; init; } = 5;

        /// <summary>
        /// Tiempo que se busca en un conjunto pequeño con cada estructura antes de medir, para que .NET termine de
        /// optimizar el código. Las pruebas funcionales, que no miden tiempos, usan cero.
        /// </summary>
        public TimeSpan JitWarmUpDuration { get; init; } = TimeSpan.FromSeconds(1);

        /// <summary>Semilla fija para que todas las ejecuciones usen los mismos datos.</summary>
        public int Seed { get; init; } = 12345;
    }
}
