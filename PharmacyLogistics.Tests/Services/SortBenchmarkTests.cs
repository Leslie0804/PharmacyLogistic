using PharmacyLogistics.Algorithms;
using PharmacyLogistics.Services;

namespace PharmacyLogistics.Tests.Services
{
    /// <summary>Pruebas funcionales del motor con tamaños pequeños (rápidas; corren en la corrida normal).</summary>
    public class SortBenchmarkTests
    {
        private static readonly SortBenchmarkSettings SmallSettings = new()
        {
            Sizes = [200, 1_000],
            Repetitions = 3,
            JitWarmUpDuration = TimeSpan.Zero
        };

        [Fact]
        public void Run_SmallSizes_ReturnsVerifiedResultsBySizeAndDataKind()
        {
            SortBenchmarkResult[] results = RunWith(new QuickSorter<int>(), new RecordingProgress());

            Assert.Equal(6, results.Length);
            Assert.Equal(SortDataKind.Random, results[0].DataKind);
            Assert.Equal(SortDataKind.Sorted, results[1].DataKind);
            Assert.Equal(SortDataKind.Reversed, results[2].DataKind);
            Assert.Equal(200, results[2].Size);
            Assert.Equal(1_000, results[3].Size);
            foreach (SortBenchmarkResult result in results)
            {
                Assert.True(result.IsVerified, $"{result.DataKind} n={result.Size} no verificó");
                Assert.Equal(3, result.Repetitions);
                Assert.Equal("O(n log n)", result.TheoreticalComplexity);
                Assert.Equal("QuickSort (mediana de tres)", result.Algorithm);
            }
        }

        [Fact]
        public void Run_TimeSummary_MedianAndAverageBetweenMinimumAndMaximum()
        {
            foreach (SortBenchmarkResult result in RunWith(new QuickSorter<int>(), new RecordingProgress()))
            {
                Assert.True(result.MinimumMilliseconds >= 0);
                Assert.InRange(result.MedianMilliseconds, result.MinimumMilliseconds, result.MaximumMilliseconds);
                Assert.InRange(result.AverageMilliseconds, result.MinimumMilliseconds, result.MaximumMilliseconds);
            }
        }

        // Las operaciones no dependen del reloj: con la misma semilla, dos ejecuciones cuentan exactamente lo mismo.
        [Fact]
        public void Run_Twice_CountsSameComparisonsAndSwaps()
        {
            SortBenchmarkResult[] first = RunWith(new QuickSorter<int>(), new RecordingProgress());
            SortBenchmarkResult[] second = RunWith(new QuickSorter<int>(), new RecordingProgress());

            for (int i = 0; i < first.Length; i++)
            {
                Assert.Equal(first[i].Comparisons, second[i].Comparisons);
                Assert.Equal(first[i].Swaps, second[i].Swaps);
            }
        }

        // Los datos ordenados traen algunos valores repetidos y Hoare intercambia los iguales al pivote (así balancea
        // la partición), por eso no son 0 intercambios, pero sí muchos menos que con datos aleatorios.
        [Fact]
        public void Run_SortedInput_FewSwapsAndComparisonsCloseToNLogN()
        {
            SortBenchmarkResult[] results = RunWith(new QuickSorter<int>(), new RecordingProgress());

            Assert.True(results[4].Swaps * 10 < results[3].Swaps, $"{results[4].Swaps} vs {results[3].Swaps}");
            foreach (SortBenchmarkResult result in results)
            {
                Assert.InRange(result.ComparisonsPerNLogN, 0.5, 3);
            }
        }

        [Fact]
        public void Run_ReportsEachResultAsSoonAsItIsMeasured()
        {
            var progress = new RecordingProgress();
            var benchmark = new SortBenchmark(SmallSettings, new QuickSorter<int>());

            SortBenchmarkResult[] results = benchmark.Run(progress, CancellationToken.None);

            Assert.Equal(6, benchmark.MeasurementCount);
            Assert.Equal(6, progress.ReportCount);
            Assert.Same(results[^1], progress.LastResult);
        }

        // Un "ordenamiento" que no hace nada solo acierta cuando los datos ya venían ordenados.
        [Fact]
        public void Run_SorterThatDoesNothing_IsMarkedAsNotVerified()
        {
            SortBenchmarkResult[] results = RunWith(new DoNothingSorter(), new RecordingProgress());

            Assert.False(results[0].IsVerified);
            Assert.True(results[1].IsVerified);
            Assert.False(results[2].IsVerified);
        }

        // Deja el arreglo en orden ascendente pero con otros valores: la verificación también lo detecta.
        [Fact]
        public void Run_SorterThatLosesElements_IsMarkedAsNotVerified()
        {
            SortBenchmarkResult[] results = RunWith(new ZeroFillingSorter(), new RecordingProgress());

            Assert.All(results, result => Assert.False(result.IsVerified));
        }

        [Fact]
        public void Run_CancelledToken_ThrowsOperationCanceledException()
        {
            using var cancellation = new CancellationTokenSource();
            cancellation.Cancel();
            var benchmark = new SortBenchmark(SmallSettings, new QuickSorter<int>());

            Assert.ThrowsAny<OperationCanceledException>(
                () => benchmark.Run(new RecordingProgress(), cancellation.Token));
        }

        [Fact]
        public void InvalidArguments_Throw()
        {
            var sorter = new QuickSorter<int>();
            Assert.Throws<ArgumentNullException>(() => new SortBenchmark(null!, sorter));
            Assert.Throws<ArgumentNullException>(() => new SortBenchmark(SmallSettings, null!));
            Assert.Throws<ArgumentOutOfRangeException>(
                () => new SortBenchmark(new SortBenchmarkSettings { Sizes = [1] }, sorter));
            Assert.Throws<ArgumentOutOfRangeException>(
                () => new SortBenchmark(new SortBenchmarkSettings { Repetitions = 0 }, sorter));
            Assert.Throws<ArgumentOutOfRangeException>(() => new SortBenchmark(
                new SortBenchmarkSettings { JitWarmUpDuration = TimeSpan.FromSeconds(-1) }, sorter));
            Assert.Throws<ArgumentNullException>(
                () => new SortBenchmark(SmallSettings, sorter).Run(null!, CancellationToken.None));
        }

        private static SortBenchmarkResult[] RunWith(ISorter<int> sorter, RecordingProgress progress)
        {
            return new SortBenchmark(SmallSettings, sorter).Run(progress, CancellationToken.None);
        }

        /// <summary>Guarda los avances en el mismo hilo (Progress&lt;T&gt; los enviaría a otro hilo).</summary>
        private sealed class RecordingProgress : IProgress<SortBenchmarkResult>
        {
            public int ReportCount { get; private set; }

            public SortBenchmarkResult? LastResult { get; private set; }

            public void Report(SortBenchmarkResult value)
            {
                ReportCount++;
                LastResult = value;
            }
        }

        private sealed class DoNothingSorter : ISorter<int>
        {
            public SortStatistics Sort(int[] items, IComparer<int> comparer) => new(0, 0);
        }

        private sealed class ZeroFillingSorter : ISorter<int>
        {
            public SortStatistics Sort(int[] items, IComparer<int> comparer)
            {
                Array.Fill(items, 0);
                return new SortStatistics(0, 0);
            }
        }
    }
}
