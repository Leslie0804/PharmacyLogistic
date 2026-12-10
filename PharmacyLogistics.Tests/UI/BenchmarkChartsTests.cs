using PharmacyLogistics.Services;
using PharmacyLogistics.UI;

namespace PharmacyLogistics.Tests.UI
{
    public class BenchmarkChartsTests
    {
        private const double Constant = 2e-7;
        private static readonly int[] Sizes = [10_000, 50_000, 100_000];

        // Si los tiempos son exactamente c·n·log₂ n, el ajuste recupera c y la curva pasa por todos los puntos.
        [Fact]
        public void SortTimes_ExactNLogNTimes_FittedCurveGoesThroughEveryPoint()
        {
            ChartDefinition chart = BenchmarkCharts.SortTimes(CreateSortResults());

            Assert.Equal(ChartScale.Linear, chart.YScale);
            Assert.Equal(6, chart.SeriesCount);
            ChartSeries measured = chart.SeriesAt(0);
            ChartSeries curve = chart.SeriesAt(1);
            Assert.Equal(ChartSeriesKind.Measured, measured.Kind);
            Assert.Equal(ChartSeriesKind.Theoretical, curve.Kind);
            Assert.Contains("c = 2E-7", curve.Name);
            Assert.Equal(0, curve.XAt(0));
            Assert.Equal(100_000, curve.XAt(curve.PointCount - 1));
            Assert.Equal(measured.YAt(2), curve.YAt(curve.PointCount - 1), 9);
        }

        // La gráfica de comparaciones no ajusta: la curva de referencia vale exactamente n·log₂ n.
        [Fact]
        public void SortComparisons_ReferenceCurveIsNLogNWithoutFit()
        {
            ChartDefinition chart = BenchmarkCharts.SortComparisons(CreateSortResults());

            Assert.Equal(4, chart.SeriesCount);
            ChartSeries reference = chart.SeriesAt(3);
            Assert.Equal(ChartSeriesKind.Theoretical, reference.Kind);
            Assert.Contains("sin ajuste", reference.Name);
            Assert.Equal(BenchmarkCharts.NLogN(100_000), reference.YAt(reference.PointCount - 1), 6);
            Assert.Equal(1_000_000, chart.SeriesAt(0).YAt(2));
        }

        // Resultados parciales (un benchmark cancelado) o vacíos no deben fallar.
        [Fact]
        public void PartialAndEmptyResults_DoNotThrow()
        {
            SortBenchmarkResult[] onlyFirst = [CreateSortResults()[0]];

            Assert.Equal(2, BenchmarkCharts.SortTimes(onlyFirst).SeriesCount);
            Assert.Equal(0, BenchmarkCharts.SortTimes([]).SeriesCount);
            Assert.Equal(0, BenchmarkCharts.SortComparisons([]).SeriesCount);
            Assert.Equal(0, BenchmarkCharts.SearchTimes([]).SeriesCount);
        }

        [Fact]
        public void SearchCharts_UseLogScaleAndTheTheoreticalFunctionOfEachStructure()
        {
            SearchBenchmarkResult[] results = CreateSearchResults();

            ChartDefinition times = BenchmarkCharts.SearchTimes(results);
            ChartDefinition comparisons = BenchmarkCharts.SearchComparisons(results);

            Assert.Equal(ChartScale.Logarithmic, times.YScale);
            Assert.Equal(6, times.SeriesCount);
            Assert.Contains("c·1", times.SeriesAt(1).Name);
            Assert.Contains("c·log₂ n", times.SeriesAt(3).Name);
            Assert.Contains("c·n", times.SeriesAt(5).Name);
            ChartSeries sequentialTheory = comparisons.SeriesAt(5);
            Assert.Equal(100_000, sequentialTheory.YAt(sequentialTheory.PointCount - 1), 6);
        }

        [Fact]
        public void NullResults_ThrowArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => BenchmarkCharts.SortTimes(null!));
            Assert.Throws<ArgumentNullException>(() => BenchmarkCharts.SearchComparisons(null!));
        }

        // Tiempo = c·n·log₂ n exacto; comparaciones = 10·n (para distinguirlas de la referencia).
        private static SortBenchmarkResult[] CreateSortResults()
        {
            var results = new SortBenchmarkResult[Sizes.Length * 3];
            int next = 0;
            foreach (SortDataKind kind in new[] { SortDataKind.Random, SortDataKind.Sorted, SortDataKind.Reversed })
            {
                foreach (int size in Sizes)
                {
                    results[next++] = CreateSortResult(kind, size);
                }
            }

            return results;
        }

        private static SortBenchmarkResult CreateSortResult(SortDataKind kind, int size)
        {
            double milliseconds = Constant * BenchmarkCharts.NLogN(size);
            return new SortBenchmarkResult
            {
                Algorithm = "QuickSort",
                Size = size,
                DataKind = kind,
                Repetitions = 5,
                MedianMilliseconds = milliseconds,
                AverageMilliseconds = milliseconds,
                MinimumMilliseconds = milliseconds,
                MaximumMilliseconds = milliseconds,
                Comparisons = 10L * size,
                Swaps = size,
                TheoreticalComplexity = "O(n log n)",
                IsVerified = true
            };
        }

        private static SearchBenchmarkResult[] CreateSearchResults()
        {
            SearchStructureKind[] kinds =
                [SearchStructureKind.HashTable, SearchStructureKind.BinarySearchTree, SearchStructureKind.Sequential];
            var results = new SearchBenchmarkResult[Sizes.Length * kinds.Length];
            int next = 0;
            foreach (int size in Sizes)
            {
                foreach (SearchStructureKind kind in kinds)
                {
                    results[next++] = CreateSearchResult(kind, size);
                }
            }

            return results;
        }

        private static SearchBenchmarkResult CreateSearchResult(SearchStructureKind kind, int size)
        {
            return new SearchBenchmarkResult
            {
                Structure = kind,
                Size = size,
                QueryCount = 1_000,
                AverageMilliseconds = size / 1_000.0,
                AverageComparisonsPerSearch = kind == SearchStructureKind.Sequential ? 0.75 * size : 2,
                TheoreticalComplexity = "O(?)",
                StructureDetail = "prueba",
                IsVerified = true
            };
        }
    }
}
