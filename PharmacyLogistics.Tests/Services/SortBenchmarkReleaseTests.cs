using System.Runtime.InteropServices;
using PharmacyLogistics.Algorithms;
using PharmacyLogistics.Services;
using Xunit.Abstractions;

namespace PharmacyLogistics.Tests.Services
{
    /// <summary>
    /// Benchmark de ordenamiento con 10,000, 50,000 y 100,000 elementos. Se omite en la corrida normal; ejecutar con
    /// PHARMACYLOGISTICS_BENCHMARKS=1 y --filter Category=Benchmark en configuración Release.
    /// </summary>
    [Trait("Category", "Benchmark")]
    public class SortBenchmarkReleaseTests
    {
        private readonly ITestOutputHelper output;

        public SortBenchmarkReleaseTests(ITestOutputHelper output)
        {
            this.output = output;
        }

        [BenchmarkFact]
        public void QuickSort_AllSizesAndDataKinds_AreVerifiedAndGrowLikeNLogN()
        {
            var benchmark = new SortBenchmark(new SortBenchmarkSettings(), new QuickSorter<int>());
            SortBenchmarkResult[] results = benchmark.Run(new Progress<SortBenchmarkResult>(), CancellationToken.None);

            WriteEnvironment();
            foreach (SortBenchmarkResult result in results)
            {
                WriteResult(result);
                Assert.True(result.IsVerified);
            }

            WriteGrowth(results);
        }

        // Crecimiento medido entre tamaños consecutivos del mismo tipo de datos, contra el que predice n log n.
        private void WriteGrowth(SortBenchmarkResult[] results)
        {
            output.WriteLine("Datos | n anterior → n | ×tiempo (mediana) | ×comparaciones | ×n log n teórico");
            for (int i = 3; i < results.Length; i++)
            {
                SortBenchmarkResult previous = results[i - 3];
                SortBenchmarkResult current = results[i];
                output.WriteLine($"{current.DataKind} | {previous.Size:N0} → {current.Size:N0} | " +
                                 $"{current.MedianMilliseconds / previous.MedianMilliseconds:0.00} | " +
                                 $"{(double)current.Comparisons / previous.Comparisons:0.00} | " +
                                 $"{current.NLogN / previous.NLogN:0.00}");
            }
        }

        private void WriteResult(SortBenchmarkResult result)
        {
            output.WriteLine($"{result.Algorithm} | {result.Size:N0} | {result.DataKind} | " +
                             $"{result.MedianMilliseconds:0.000} | {result.AverageMilliseconds:0.000} | " +
                             $"{result.MinimumMilliseconds:0.000} | {result.MaximumMilliseconds:0.000} | " +
                             $"{result.Comparisons:N0} | {result.Swaps:N0} | {result.ComparisonsPerNLogN:0.000} | " +
                             $"{result.TheoreticalComplexity} | {result.IsVerified}");
        }

        private void WriteEnvironment()
        {
#if DEBUG
            output.WriteLine("ADVERTENCIA: compilado en Debug; los tiempos válidos son los de Release.");
#else
            output.WriteLine("Configuración: Release");
#endif
            output.WriteLine($"Runtime: {RuntimeInformation.FrameworkDescription}, " +
                             $"{RuntimeInformation.ProcessArchitecture}, {RuntimeInformation.OSDescription}");
            output.WriteLine($"Procesadores lógicos: {Environment.ProcessorCount}");
            output.WriteLine("Algoritmo | n | Datos | Mediana (ms) | Promedio | Mínimo | Máximo | Comparaciones | " +
                             "Intercambios | Comp./(n log₂ n) | Teórica | Verificado");
        }
    }
}
