using PharmacyLogistics.Algorithms;
using PharmacyLogistics.Domain;
using PharmacyLogistics.Services;

namespace PharmacyLogistics.Tests.Domain
{
    public class PackageComparerTests
    {
        private static readonly SampleScenario Scenario = new SampleScenarioGenerator().Generate();

        private readonly QuickSorter<Package> sorter = new();

        [Fact]
        public void Urgency_FollowsDispatchPriority_ExpressControlledRefrigeratedStandard()
        {
            Package[] packages =
            [
                CreatePackage(new("G-1", ServiceLevel.Standard, StorageType.Ambient)),
                CreatePackage(new("G-2", ServiceLevel.Standard, StorageType.Refrigerated)),
                CreatePackage(new("G-3", ServiceLevel.Express, StorageType.Ambient)),
                CreatePackage(new("G-4", ServiceLevel.Standard, StorageType.Controlled))
            ];

            sorter.Sort(packages, new PackageUrgencyComparer());

            Assert.Equal(["G-3", "G-4", "G-2", "G-1"], TrackingNumbersOf(packages));
        }

        [Fact]
        public void Urgency_SameUrgency_HeaviestFirstThenTrackingNumber()
        {
            Package[] packages =
            [
                CreatePackage(new("G-3", ServiceLevel.Standard, StorageType.Ambient, WeightKg: 1.0)),
                CreatePackage(new("G-2", ServiceLevel.Standard, StorageType.Ambient, WeightKg: 2.0)),
                CreatePackage(new("G-1", ServiceLevel.Standard, StorageType.Ambient, WeightKg: 1.0)),
                CreatePackage(new("G-4", ServiceLevel.Express, StorageType.Ambient, WeightKg: 0.5))
            ];

            sorter.Sort(packages, new PackageUrgencyComparer());

            Assert.Equal(["G-4", "G-2", "G-1", "G-3"], TrackingNumbersOf(packages));
        }

        [Fact]
        public void Weight_LightestFirst_TieByTrackingNumber()
        {
            Package[] packages =
            [
                CreatePackage(new("G-3", ServiceLevel.Express, StorageType.Ambient, WeightKg: 2.5)),
                CreatePackage(new("G-2", ServiceLevel.Standard, StorageType.Ambient, WeightKg: 0.5)),
                CreatePackage(new("G-1", ServiceLevel.Standard, StorageType.Ambient, WeightKg: 2.5))
            ];

            sorter.Sort(packages, new PackageWeightComparer());

            Assert.Equal(["G-2", "G-1", "G-3"], TrackingNumbersOf(packages));
        }

        [Fact]
        public void PostalCode_Ascending_TieByTrackingNumber()
        {
            Package[] packages =
            [
                CreatePackage(new("G-1", ServiceLevel.Standard, StorageType.Ambient, PostalCode: "58200")),
                CreatePackage(new("G-3", ServiceLevel.Standard, StorageType.Ambient, PostalCode: "58000")),
                CreatePackage(new("G-2", ServiceLevel.Standard, StorageType.Ambient, PostalCode: "58200"))
            ];

            sorter.Sort(packages, new PackagePostalCodeComparer());

            Assert.Equal(["G-3", "G-1", "G-2"], TrackingNumbersOf(packages));
        }

        [Fact]
        public void Comparers_AreConsistent_SameIsZeroAndOrderIsAntisymmetric()
        {
            Package light = CreatePackage(new("G-1", ServiceLevel.Standard, StorageType.Ambient, WeightKg: 1.0));
            Package heavy = CreatePackage(new("G-2", ServiceLevel.Express, StorageType.Ambient, WeightKg: 3.0));
            PackageComparer[] comparers =
                [new PackageWeightComparer(), new PackagePostalCodeComparer(), new PackageUrgencyComparer()];

            foreach (PackageComparer comparer in comparers)
            {
                Assert.Equal(0, comparer.Compare(light, light));
                Assert.Equal(-Math.Sign(comparer.Compare(light, heavy)), Math.Sign(comparer.Compare(heavy, light)));
                Assert.NotEqual(0, comparer.Compare(light, heavy));
            }
        }

        [Fact]
        public void NullPackage_ThrowsArgumentNullException()
        {
            Package package = CreatePackage(new("G-1", ServiceLevel.Standard, StorageType.Ambient));
            var comparer = new PackageWeightComparer();

            var exception = Assert.Throws<ArgumentNullException>(() => comparer.Compare(package, null));
            Assert.Throws<ArgumentNullException>(() => comparer.Compare(null, package));
            Assert.Contains("paquete nulo", exception.Message);
        }

        // Las verificaciones revisan las reglas directamente (no con el mismo comparador) sobre los 80 paquetes.
        [Fact]
        public void ScenarioPackages_ByWeight_AreNonDecreasing()
        {
            Package[] packages = SortScenarioPackages(new PackageWeightComparer());

            for (int i = 1; i < packages.Length; i++)
            {
                Assert.True(packages[i - 1].WeightKg <= packages[i].WeightKg);
            }
        }

        [Fact]
        public void ScenarioPackages_ByPostalCode_AreNonDecreasing()
        {
            Package[] packages = SortScenarioPackages(new PackagePostalCodeComparer());

            for (int i = 1; i < packages.Length; i++)
            {
                Assert.True(string.CompareOrdinal(packages[i - 1].PostalCode, packages[i].PostalCode) <= 0);
            }
        }

        [Fact]
        public void ScenarioPackages_ByUrgency_MostUrgentFirstAndHeaviestWithinEachLevel()
        {
            Package[] packages = SortScenarioPackages(new PackageUrgencyComparer());

            for (int i = 1; i < packages.Length; i++)
            {
                Package previous = packages[i - 1];
                Package current = packages[i];
                Assert.True(previous.Urgency >= current.Urgency);
                Assert.True(previous.Urgency != current.Urgency || previous.WeightKg >= current.WeightKg);
            }
        }

        private Package[] SortScenarioPackages(PackageComparer comparer)
        {
            Package[] packages = Scenario.Packages;
            sorter.Sort(packages, comparer);
            Assert.Equal(Scenario.PackageCount, packages.Length);
            return packages;
        }

        private static string[] TrackingNumbersOf(Package[] packages)
        {
            string[] trackingNumbers = new string[packages.Length];
            for (int i = 0; i < packages.Length; i++)
            {
                trackingNumbers[i] = packages[i].TrackingNumber;
            }

            return trackingNumbers;
        }

        /// <summary>Datos de un paquete de prueba con un solo medicamento.</summary>
        private readonly record struct PackageSpec(
            string TrackingNumber,
            ServiceLevel ServiceLevel,
            StorageType StorageType,
            double WeightKg = 1.0,
            string PostalCode = "58000");

        private static Package CreatePackage(PackageSpec spec)
        {
            var order = new Order
            {
                Id = $"PED-{spec.TrackingNumber}",
                Pharmacy = CreatePharmacy(spec.PostalCode),
                ServiceLevel = spec.ServiceLevel,
                ArrivalSequence = 1
            };
            order.AddLine(new OrderLine(TestEntities.CreateMedicine("MED-X", spec.StorageType, spec.WeightKg), 1));
            return new Package(spec.TrackingNumber, order);
        }

        private static DistributionNode CreatePharmacy(string postalCode)
        {
            return new DistributionNode
            {
                Id = "FAR-01",
                Name = "Farmacia de prueba",
                NodeType = NodeType.Pharmacy,
                PostalCode = postalCode,
                X = 10,
                Y = 20
            };
        }
    }
}
