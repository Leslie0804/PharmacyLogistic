using PharmacyLogistics.Services;

namespace PharmacyLogistics.Tests.Services
{
    /// <summary>Pruebas funcionales del motor con tamaños pequeños (rápidas; corren en la corrida normal).</summary>
    public class SearchBenchmarkTests
    {
        private static readonly SearchBenchmarkSettings SmallSettings = new()
        {
            Sizes = [200, 1_000],
            QueryCount = 100,
            Repetitions = 2,
            JitWarmUpDuration = TimeSpan.Zero
        };

        [Fact]
        public void Run_SmallSizes_ReturnsVerifiedResultsInStructureOrder()
        {
            SearchBenchmarkResult[] results = new SearchBenchmark(SmallSettings).Run(CancellationToken.None);

            Assert.Equal(6, results.Length);
            Assert.Equal(SearchStructureKind.HashTable, results[0].Structure);
            Assert.Equal(SearchStructureKind.BinarySearchTree, results[1].Structure);
            Assert.Equal(SearchStructureKind.Sequential, results[2].Structure);
            Assert.Equal(1_000, results[5].Size);
            foreach (SearchBenchmarkResult result in results)
            {
                Assert.True(result.IsVerified, $"{result.Structure} n={result.Size} no verificó");
                Assert.True(result.AverageMilliseconds >= 0);
            }
        }

        [Fact]
        public void Run_Comparisons_HashBelowTreeBelowSequential()
        {
            SearchBenchmarkResult[] results = new SearchBenchmark(SmallSettings).Run(CancellationToken.None);

            // n = 1,000: hash ≈ 1-2, ABB ≈ log2(n) ≈ 10-25, secuencial ≈ 3n/4 (mitad aciertos, mitad fallos).
            Assert.True(results[3].AverageComparisonsPerSearch < 5);
            Assert.True(results[4].AverageComparisonsPerSearch < 40);
            Assert.True(results[5].AverageComparisonsPerSearch > 500);
        }

        [Fact]
        public void RunWithProgress_ReportsEachResultInOrder()
        {
            var progress = new RecordingProgress();
            var benchmark = new SearchBenchmark(SmallSettings);

            SearchBenchmarkResult[] results = benchmark.Run(progress, CancellationToken.None);

            Assert.Equal(6, benchmark.MeasurementCount);
            Assert.Equal(results.Length, progress.Count);
            for (int i = 0; i < results.Length; i++)
            {
                Assert.Same(results[i], progress.Reported[i]);
            }

            Assert.Throws<ArgumentNullException>(() => benchmark.Run(null!, CancellationToken.None));
        }

        [Fact]
        public void Run_CancelledToken_ThrowsOperationCanceledException()
        {
            using var cancellation = new CancellationTokenSource();
            cancellation.Cancel();

            Assert.ThrowsAny<OperationCanceledException>(
                () => new SearchBenchmark(SmallSettings).Run(cancellation.Token));
        }

        [Fact]
        public void Constructor_InvalidSettings_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => new SearchBenchmark(null!));
            Assert.Throws<ArgumentOutOfRangeException>(
                () => new SearchBenchmark(new SearchBenchmarkSettings { Sizes = [0] }));
            Assert.Throws<ArgumentOutOfRangeException>(
                () => new SearchBenchmark(new SearchBenchmarkSettings { Repetitions = 0 }));
        }

        /// <summary>Guarda los resultados reportados en el mismo hilo, en orden.</summary>
        private sealed class RecordingProgress : IProgress<SearchBenchmarkResult>
        {
            public SearchBenchmarkResult[] Reported { get; } = new SearchBenchmarkResult[6];

            public int Count { get; private set; }

            public void Report(SearchBenchmarkResult value) => Reported[Count++] = value;
        }
    }
}
