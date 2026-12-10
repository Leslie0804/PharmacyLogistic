using System.Globalization;
using PharmacyLogistics.Domain;
using PharmacyLogistics.Services;
using Xunit.Abstractions;

namespace PharmacyLogistics.Tests.Services
{
    public class MedicineCatalogTests
    {
        private static readonly DateOnly ReferenceDate = SampleScenarioGenerator.ReferenceDate;
        private static readonly CompareInfo SpanishCompare = CultureInfo.GetCultureInfo("es-MX").CompareInfo;

        private readonly ITestOutputHelper output;

        public MedicineCatalogTests(ITestOutputHelper output)
        {
            this.output = output;
        }

        private static MedicineCatalog CreateSampleCatalog() =>
            new(new SampleScenarioGenerator().Generate().Medicines, ReferenceDate);

        private static Medicine CreateNamedMedicine(int number, string name)
        {
            return new Medicine
            {
                Code = $"MED-{number:0000}",
                GenericName = name,
                StorageType = StorageType.Ambient,
                WeightKg = 0.2,
                Price = 50m
            };
        }

        private static MedicineRegistration CreateRegistration(string name) => new()
        {
            GenericName = name,
            StorageType = StorageType.Refrigerated,
            WeightKg = 0.4,
            Price = 120m,
            BatchExpirationDate = ReferenceDate.AddDays(365),
            BatchQuantity = 50
        };

        private static void AssertAlphabetical(Medicine[] medicines)
        {
            for (int i = 1; i < medicines.Length; i++)
            {
                int comparison = SpanishCompare.Compare(
                    medicines[i - 1].GenericName, medicines[i].GenericName, CompareOptions.IgnoreCase);
                Assert.True(comparison < 0, $"'{medicines[i - 1].GenericName}' antes de '{medicines[i].GenericName}'");
            }
        }

        [Fact]
        public void SampleCatalog_Has55InAlphabeticalOrderAndShallowTree()
        {
            MedicineCatalog catalog = CreateSampleCatalog();

            Medicine[] alphabetical = catalog.GetAlphabetical();

            Assert.Equal(55, catalog.Count);
            Assert.Equal(55, alphabetical.Length);
            AssertAlphabetical(alphabetical);
            output.WriteLine($"Altura del ABB con 55 medicamentos barajados: {catalog.TreeHeight}");
            output.WriteLine($"Cubetas de la tabla hash: {catalog.HashCapacity}");
            Assert.True(catalog.TreeHeight <= 20, $"altura: {catalog.TreeHeight}");
        }

        [Fact]
        public void SortedNames_ShuffledInsertion_AvoidsDegenerateTree()
        {
            var medicines = new Medicine[300];
            for (int i = 0; i < medicines.Length; i++)
            {
                medicines[i] = CreateNamedMedicine(i + 1, $"Medicamento {i + 1:000}");
            }

            var catalog = new MedicineCatalog(medicines, ReferenceDate);

            output.WriteLine($"Altura con nombres ordenados y barajado: {catalog.TreeHeight} (sin barajar sería 300)");
            Assert.True(catalog.TreeHeight <= 30, $"altura: {catalog.TreeHeight}");
        }

        [Fact]
        public void GetAlphabetical_SpanishAccentsAndCase_SortLikeADictionary()
        {
            Medicine[] medicines =
            [
                CreateNamedMedicine(1, "Zinc"),
                CreateNamedMedicine(2, "Amoxicilina"),
                CreateNamedMedicine(3, "Ácido fólico"),
                CreateNamedMedicine(4, "acetato de calcio")
            ];
            var catalog = new MedicineCatalog(medicines, ReferenceDate);

            Medicine[] alphabetical = catalog.GetAlphabetical();

            Assert.Equal(new[] { "MED-0004", "MED-0003", "MED-0002", "MED-0001" },
                new[] { alphabetical[0].Code, alphabetical[1].Code, alphabetical[2].Code, alphabetical[3].Code });
        }

        [Fact]
        public void FindByCode_ExistingIgnoringCaseAndSpaces()
        {
            MedicineCatalog catalog = CreateSampleCatalog();

            Assert.Equal("MED-0050", catalog.FindByCode("MED-0050").Code);
            Assert.Equal("MED-0050", catalog.FindByCode("  med-0050 ").Code);
        }

        [Fact]
        public void FindByCode_Missing_ThrowsCatalogExceptionAndTryFindIsFalse()
        {
            MedicineCatalog catalog = CreateSampleCatalog();

            var exception = Assert.Throws<CatalogException>(() => catalog.FindByCode("MED-9999"));
            Assert.Contains("MED-9999", exception.Message);
            Assert.False(catalog.TryFindByCode("MED-9999", out _));
            Assert.False(catalog.TryFindByCode("   ", out _));
        }

        [Fact]
        public void Register_AssignsNextCodeAndIndexesInBothStructures()
        {
            MedicineCatalog catalog = CreateSampleCatalog();

            Medicine created = catalog.Register(CreateRegistration("Zzz medicamento nuevo"));

            Assert.Equal("MED-0056", created.Code);
            Assert.Equal("L0056-1", created.GetBatches()[0].BatchNumber);
            Assert.Equal(56, catalog.Count);
            Assert.Same(created, catalog.FindByCode("MED-0056"));
            Assert.Same(created, catalog.GetAlphabetical()[^1]);
        }

        [Fact]
        public void Register_DuplicateNameIgnoringCase_ThrowsAndDoesNotConsumeCode()
        {
            var catalog = new MedicineCatalog([CreateNamedMedicine(1, "Paracetamol")], ReferenceDate);

            var exception = Assert.Throws<CatalogException>(() => catalog.Register(CreateRegistration("PARACETAMOL")));

            Assert.Contains("ya existe", exception.Message);
            Assert.Equal(1, catalog.Count);
            Assert.Equal("MED-0002", catalog.Register(CreateRegistration("Ibuprofeno")).Code);
        }

        [Fact]
        public void Register_ExpirationNotAfterReferenceDate_ThrowsCatalogException()
        {
            var catalog = new MedicineCatalog([], ReferenceDate);
            MedicineRegistration expired = CreateRegistration("Loratadina");
            expired = new MedicineRegistration
            {
                GenericName = expired.GenericName,
                StorageType = expired.StorageType,
                WeightKg = expired.WeightKg,
                Price = expired.Price,
                BatchExpirationDate = ReferenceDate,
                BatchQuantity = expired.BatchQuantity
            };

            var exception = Assert.Throws<CatalogException>(() => catalog.Register(expired));

            Assert.Contains("caducidad", exception.Message);
            Assert.Equal(0, catalog.Count);
        }

        [Fact]
        public void Register_InvalidWeight_ThrowsDomainValidationAndLeavesCatalogIntact()
        {
            var catalog = new MedicineCatalog([], ReferenceDate);
            var invalid = new MedicineRegistration
            {
                GenericName = "Loratadina",
                StorageType = StorageType.Ambient,
                WeightKg = 0,
                Price = 10m,
                BatchExpirationDate = ReferenceDate.AddDays(30),
                BatchQuantity = 5
            };

            Assert.Throws<DomainValidationException>(() => catalog.Register(invalid));

            Assert.Equal(0, catalog.Count);
            Assert.Equal("MED-0001", catalog.Register(CreateRegistration("Loratadina")).Code);
        }

        [Fact]
        public void Remove_TakesMedicineOutOfBothIndexes()
        {
            MedicineCatalog catalog = CreateSampleCatalog();
            Medicine removed = catalog.FindByCode("MED-0010");

            catalog.Remove("med-0010");

            Assert.Equal(54, catalog.Count);
            Assert.False(catalog.TryFindByCode("MED-0010", out _));
            Assert.DoesNotContain(removed, catalog.GetAlphabetical());
            Assert.Throws<CatalogException>(() => catalog.Remove("MED-0010"));
        }

        [Fact]
        public void Remove_ThenRegisterSameName_IsAllowed()
        {
            var catalog = new MedicineCatalog([CreateNamedMedicine(1, "Paracetamol")], ReferenceDate);

            catalog.Remove("MED-0001");
            Medicine again = catalog.Register(CreateRegistration("Paracetamol"));

            Assert.Equal("MED-0002", again.Code);
            Assert.Equal(1, catalog.Count);
        }

        [Fact]
        public void NullArguments_ThrowArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => new MedicineCatalog(null!, ReferenceDate));
            var catalog = new MedicineCatalog([], ReferenceDate);
            Assert.Throws<ArgumentNullException>(() => catalog.Register(null!));
        }
    }
}
