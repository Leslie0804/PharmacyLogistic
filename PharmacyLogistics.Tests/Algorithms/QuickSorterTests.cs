using System.Diagnostics;
using PharmacyLogistics.Algorithms;

namespace PharmacyLogistics.Tests.Algorithms
{
    public class QuickSorterTests
    {
        private const int LargeSize = 100_000;
        private static readonly TimeSpan LargeSortTimeLimit = TimeSpan.FromSeconds(5);
        private static readonly IComparer<int> Ascending = Comparer<int>.Default;

        private readonly QuickSorter<int> sorter = new();

        // Los conteos coinciden con la prueba de escritorio de docs/fase-6-ordenamiento-y-benchmarks.md (sección 3.3).
        [Fact]
        public void VerificationValues_FiveElements_AreSorted()
        {
            int[] items = [5, 1, 4, 2, 3];

            SortStatistics statistics = sorter.Sort(items, Ascending);

            Assert.Equal([1, 2, 3, 4, 5], items);
            Assert.Equal(16, statistics.Comparisons);
            Assert.Equal(6, statistics.Swaps);
        }

        [Fact]
        public void EmptyAndSingleElement_AreUnchangedWithoutComparisons()
        {
            int[] empty = [];
            int[] single = [7];

            SortStatistics emptyStatistics = sorter.Sort(empty, Ascending);
            SortStatistics singleStatistics = sorter.Sort(single, Ascending);

            Assert.Empty(empty);
            Assert.Equal([7], single);
            Assert.Equal(0, emptyStatistics.Comparisons + emptyStatistics.Swaps);
            Assert.Equal(0, singleStatistics.Comparisons + singleStatistics.Swaps);
        }

        [Fact]
        public void ThreeSortedElements_ThreeComparisonsAndNoSwaps()
        {
            int[] items = [1, 2, 3];

            SortStatistics statistics = sorter.Sort(items, Ascending);

            Assert.Equal([1, 2, 3], items);
            Assert.Equal(3, statistics.Comparisons);
            Assert.Equal(0, statistics.Swaps);
        }

        [Fact]
        public void ThreeReversedElements_ThreeComparisonsAndThreeSwaps()
        {
            int[] items = [3, 2, 1];

            SortStatistics statistics = sorter.Sort(items, Ascending);

            Assert.Equal([1, 2, 3], items);
            Assert.Equal(3, statistics.Comparisons);
            Assert.Equal(3, statistics.Swaps);
        }

        // Todos los tamaños de 0 a 60 (alrededor del límite de 3 elementos y de varias particiones), con muchos
        // valores repetidos: el resultado debe quedar ordenado y conservar exactamente los mismos valores.
        [Fact]
        public void SmallRandomArrays_WithDuplicates_AreSortedPermutations()
        {
            var random = new Random(2026);
            for (int size = 0; size <= 60; size++)
            {
                for (int attempt = 0; attempt < 50; attempt++)
                {
                    int[] items = CreateRandom(random, size, distinctValues: 5);
                    int[] countsBefore = CountValues(items, 5);

                    sorter.Sort(items, Ascending);

                    AssertAscending(items);
                    Assert.Equal(countsBefore, CountValues(items, 5));
                }
            }
        }

        [Fact]
        public void LargeRandomDistinct_IsSortedQuicklyWithNLogNComparisons()
        {
            int[] items = CreateShuffledRange(new Random(2026), LargeSize);

            SortStatistics statistics = SortLarge(items);

            AssertIsRange(items);
            AssertNLogNComparisons(statistics, LargeSize);
        }

        [Fact]
        public void LargeAlreadySorted_IsNotQuadratic()
        {
            int[] items = CreateRange(LargeSize);

            SortStatistics statistics = SortLarge(items);

            AssertIsRange(items);
            AssertNLogNComparisons(statistics, LargeSize);
            Assert.Equal(0, statistics.Swaps);
        }

        [Fact]
        public void LargeReversed_IsNotQuadratic()
        {
            int[] items = new int[LargeSize];
            for (int i = 0; i < LargeSize; i++)
            {
                items[i] = LargeSize - 1 - i;
            }

            SortStatistics statistics = SortLarge(items);

            AssertIsRange(items);
            AssertNLogNComparisons(statistics, LargeSize);
        }

        // Con una partición que no detuviera los índices en los iguales (o de Lomuto), todos iguales sería O(n²).
        [Fact]
        public void LargeAllEqual_IsNotQuadratic()
        {
            int[] items = new int[LargeSize];
            Array.Fill(items, 42);

            SortStatistics statistics = SortLarge(items);

            Assert.All(items, value => Assert.Equal(42, value));
            AssertNLogNComparisons(statistics, LargeSize);
        }

        [Fact]
        public void LargeFewDistinctValues_IsSortedPermutation()
        {
            int[] items = CreateRandom(new Random(2026), LargeSize, distinctValues: 3);
            int[] countsBefore = CountValues(items, 3);

            SortStatistics statistics = SortLarge(items);

            AssertAscending(items);
            Assert.Equal(countsBefore, CountValues(items, 3));
            AssertNLogNComparisons(statistics, LargeSize);
        }

        // Forma de "montaña" (sube y luego baja): es un punto débil conocido de la mediana de tres, que aquí elige
        // pivotes menos centrados (≈ 3.6·n·log₂ n comparaciones con n = 100,000, contra ≈ 1.3 con datos aleatorios).
        // Por eso no se compara contra una constante, sino el CRECIMIENTO: al duplicar n, n log n multiplica las
        // comparaciones por ≈ 2.1 y n² por 4. Medido: 2,651,827 → 6,025,422 (×2.27).
        [Fact]
        public void LargeOrganPipe_IsSortedAndGrowsLikeNLogNNotQuadratic()
        {
            int[] half = CreateOrganPipe(LargeSize / 2);
            int[] full = CreateOrganPipe(LargeSize);

            SortStatistics halfStatistics = SortLarge(half);
            SortStatistics fullStatistics = SortLarge(full);

            AssertIsRange(half);
            AssertIsRange(full);
            double growth = (double)fullStatistics.Comparisons / halfStatistics.Comparisons;
            Assert.True(growth < 3, $"Al duplicar n, las comparaciones crecieron ×{growth:0.00} (n² sería ×4).");
        }

        [Fact]
        public void SameInputTwice_GivesSameStatistics_BecauseTheSorterHasNoState()
        {
            int[] first = CreateShuffledRange(new Random(7), 1_000);
            int[] second = (int[])first.Clone();

            SortStatistics firstStatistics = sorter.Sort(first, Ascending);
            SortStatistics secondStatistics = sorter.Sort(second, Ascending);

            Assert.Equal(firstStatistics, secondStatistics);
            Assert.Equal(first, second);
        }

        [Fact]
        public void DescendingComparer_SortsFromLargestToSmallest()
        {
            int[] items = [5, 1, 4, 2, 3];

            sorter.Sort(items, Comparer<int>.Create((first, second) => second.CompareTo(first)));

            Assert.Equal([5, 4, 3, 2, 1], items);
        }

        [Fact]
        public void NullArguments_ThrowArgumentNullException()
        {
            var nullArray = Assert.Throws<ArgumentNullException>(() => sorter.Sort(null!, Ascending));
            var nullComparer = Assert.Throws<ArgumentNullException>(() => sorter.Sort([1], null!));

            Assert.Contains("arreglo nulo", nullArray.Message);
            Assert.Contains("comparador", nullComparer.Message);
        }

        private SortStatistics SortLarge(int[] items)
        {
            long started = Stopwatch.GetTimestamp();
            SortStatistics statistics = sorter.Sort(items, Ascending);
            Assert.True(Stopwatch.GetElapsedTime(started) < LargeSortTimeLimit, "El ordenamiento tardó demasiado.");
            return statistics;
        }

        // Cota holgada: 3·n·log₂ n ≈ 5 millones para n = 100,000, contra n²/2 = 5,000 millones de un caso O(n²).
        private static void AssertNLogNComparisons(SortStatistics statistics, int size)
        {
            double limit = 3 * size * Math.Log2(size);
            Assert.True(statistics.Comparisons <= limit, $"{statistics.Comparisons} comparaciones > {limit:N0}.");
        }

        private static void AssertAscending(int[] items)
        {
            for (int i = 1; i < items.Length; i++)
            {
                Assert.True(items[i - 1] <= items[i], $"Desordenado en la posición {i}.");
            }
        }

        private static void AssertIsRange(int[] items)
        {
            for (int i = 0; i < items.Length; i++)
            {
                Assert.Equal(i, items[i]);
            }
        }

        private static int[] CreateRange(int size)
        {
            int[] items = new int[size];
            for (int i = 0; i < size; i++)
            {
                items[i] = i;
            }

            return items;
        }

        // Pares crecientes en la primera mitad e impares decrecientes en la segunda: es una permutación de 0..size-1.
        private static int[] CreateOrganPipe(int size)
        {
            int[] items = new int[size];
            for (int i = 0; i < size; i++)
            {
                items[i] = i < size / 2 ? 2 * i : (2 * (size - 1 - i)) + 1;
            }

            return items;
        }

        // Fisher-Yates: una permutación aleatoria uniforme de 0..size-1.
        private static int[] CreateShuffledRange(Random random, int size)
        {
            int[] items = CreateRange(size);
            for (int i = size - 1; i > 0; i--)
            {
                int other = random.Next(i + 1);
                (items[i], items[other]) = (items[other], items[i]);
            }

            return items;
        }

        private static int[] CreateRandom(Random random, int size, int distinctValues)
        {
            int[] items = new int[size];
            for (int i = 0; i < size; i++)
            {
                items[i] = random.Next(distinctValues);
            }

            return items;
        }

        private static int[] CountValues(int[] items, int distinctValues)
        {
            int[] counts = new int[distinctValues];
            foreach (int value in items)
            {
                counts[value]++;
            }

            return counts;
        }
    }
}
