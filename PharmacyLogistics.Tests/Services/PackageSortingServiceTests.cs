using PharmacyLogistics.Algorithms;
using PharmacyLogistics.Domain;
using PharmacyLogistics.Services;

namespace PharmacyLogistics.Tests.Services
{
    public class PackageSortingServiceTests
    {
        private static readonly SampleScenario Scenario = new SampleScenarioGenerator().Generate();

        private readonly PackageSortingService service = new(Scenario, new QuickSorter<Package>());

        [Theory]
        [InlineData(PackageSortCriterion.Weight)]
        [InlineData(PackageSortCriterion.PostalCode)]
        [InlineData(PackageSortCriterion.Urgency)]
        public void Sort_EveryCriterion_ReturnsAllPackagesInComparerOrderWithStatistics(PackageSortCriterion criterion)
        {
            PackageSortResult result = service.Sort(criterion);

            Package[] packages = result.GetPackages();
            Assert.Equal(criterion, result.Criterion);
            Assert.Equal(Scenario.PackageCount, result.Count);
            Assert.True(result.Statistics.Comparisons > 0);
            IComparer<Package> comparer = ComparerFor(criterion);
            for (int i = 1; i < packages.Length; i++)
            {
                Assert.True(comparer.Compare(packages[i - 1], packages[i]) < 0);
            }
        }

        // Se ordena una copia: el orden original del escenario no cambia.
        [Fact]
        public void Sort_DoesNotChangeTheScenario()
        {
            Package[] before = Scenario.Packages;

            service.Sort(PackageSortCriterion.Weight);

            Package[] after = Scenario.Packages;
            for (int i = 0; i < before.Length; i++)
            {
                Assert.Same(before[i], after[i]);
            }
        }

        [Fact]
        public void InvalidArguments_Throw()
        {
            Assert.Throws<ArgumentNullException>(() => new PackageSortingService(null!, new QuickSorter<Package>()));
            Assert.Throws<ArgumentNullException>(() => new PackageSortingService(Scenario, null!));
            Assert.Throws<ArgumentOutOfRangeException>(() => service.Sort((PackageSortCriterion)99));
        }

        private static IComparer<Package> ComparerFor(PackageSortCriterion criterion) => criterion switch
        {
            PackageSortCriterion.Weight => new PackageWeightComparer(),
            PackageSortCriterion.PostalCode => new PackagePostalCodeComparer(),
            _ => new PackageUrgencyComparer()
        };
    }
}
