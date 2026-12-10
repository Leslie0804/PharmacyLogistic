namespace PharmacyLogistics.Tests
{
    /// <summary>
    /// Prueba de benchmark: se omite en la corrida normal y solo se ejecuta si la variable de entorno
    /// PHARMACYLOGISTICS_BENCHMARKS vale "1". Así no se modifica el .csproj para excluirla.
    /// </summary>
    public sealed class BenchmarkFactAttribute : FactAttribute
    {
        public const string EnvironmentVariable = "PHARMACYLOGISTICS_BENCHMARKS";

        public BenchmarkFactAttribute()
        {
            if (Environment.GetEnvironmentVariable(EnvironmentVariable) != "1")
            {
                Skip = $"Benchmark excluido de la corrida normal. Ejecutar con {EnvironmentVariable}=1 " +
                       "y --filter Category=Benchmark en configuración Release.";
            }
        }
    }
}
