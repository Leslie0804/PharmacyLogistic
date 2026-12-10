using System.Runtime.InteropServices;
using PharmacyLogistics.Services;
using Xunit.Abstractions;

namespace PharmacyLogistics.Tests.Services
{
    /// <summary>
    /// Benchmark de búsqueda con 10,000, 50,000 y 100,000 claves. Se omite en la corrida normal; ejecutar con
    /// PHARMACYLOGISTICS_BENCHMARKS=1 y --filter Category=Benchmark en configuración Release.
    /// </summary>
    [Trait("Category", "Benchmark")]
    public class SearchBenchmarkReleaseTests
    {
        private readonly ITestOutputHelper output;

        public SearchBenchmarkReleaseTests(ITestOutputHelper output)
        {
            this.output = output;
        }

        [BenchmarkFact]
        public void Search_HashAndTreeBeatSequential_AtEverySize()
        {
            var benchmark = new SearchBenchmark(new SearchBenchmarkSettings());
            SearchBenchmarkResult[] results = benchmark.Run(CancellationToken.None);

            WriteEnvironment(results[0].QueryCount);
            foreach (SearchBenchmarkResult result in results)
            {
                WriteResult(result);
                Assert.True(result.IsVerified);
            }

            for (int sizeIndex = 0; sizeIndex < results.Length; sizeIndex += 3)
            {
                AssertHashAndTreeBeatSequential(results, sizeIndex);
            }
        }

        // Los resultados de cada tamaño vienen en el orden: tabla hash, ABB, secuencial.
        private void AssertHashAndTreeBeatSequential(SearchBenchmarkResult[] results, int sizeIndex)
        {
            double sequential = results[sizeIndex + 2].AverageMilliseconds;
            double hashSpeedup = sequential / results[sizeIndex].AverageMilliseconds;
            double treeSpeedup = sequential / results[sizeIndex + 1].AverageMilliseconds;
            output.WriteLine($"n = {results[sizeIndex].Size:N0}: hash {hashSpeedup:0.0}x y " +
                             $"ABB {treeSpeedup:0.0}x más rápidos que secuencial");
            Assert.True(hashSpeedup > 1);
            Assert.True(treeSpeedup > 1);
        }

        private void WriteResult(SearchBenchmarkResult result)
        {
            output.WriteLine($"{result.Structure} | {result.Size:N0} | {result.AverageMilliseconds:0.000} | " +
                             $"{result.AverageMicrosecondsPerSearch:0.000} | " +
                             $"{result.AverageComparisonsPerSearch:0.00} | {result.TheoreticalComplexity} | " +
                             $"{result.StructureDetail} | {result.IsVerified}");
        }

        private void WriteEnvironment(int queryCount)
        {
#if DEBUG
            output.WriteLine("ADVERTENCIA: compilado en Debug; los tiempos válidos son los de Release.");
#else
            output.WriteLine("Configuración: Release");
#endif
            output.WriteLine($"Runtime: {RuntimeInformation.FrameworkDescription}, " +
                             $"{RuntimeInformation.ProcessArchitecture}, {RuntimeInformation.OSDescription}");
            output.WriteLine($"Procesadores lógicos: {Environment.ProcessorCount}");
            output.WriteLine($"Búsquedas por repetición: {queryCount:N0} (mitad existentes, mitad no)");
            output.WriteLine("Estructura | n | Tiempo prom. (ms por repetición) | µs por búsqueda | " +
                             "Comparaciones prom. | Teórica | Detalle | Verificado");
        }
    }
}
