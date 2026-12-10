using PharmacyLogistics.Services;

namespace PharmacyLogistics.Tests.Services
{
    public sealed class JsonFileStoreTests : IDisposable
    {
        private readonly string folder =
            Path.Combine(Path.GetTempPath(), "PharmacyLogisticsTests", Guid.NewGuid().ToString("N"));
        private readonly JsonFileStore store = new();

        public JsonFileStoreTests() => Directory.CreateDirectory(folder);

        public void Dispose() => Directory.Delete(folder, recursive: true);

        private string PathOf(string fileName) => Path.Combine(folder, fileName);

        [Fact]
        public void SaveThenLoad_RoundTripsAnyType()
        {
            string path = PathOf("pedidos.json");
            var original = new OrderImportFile
            {
                Orders =
                [
                    new OrderImportRecord
                    {
                        PharmacyId = "FAR-01",
                        ServiceLevel = "Express",
                        TrackingNumber = "PL-900001",
                        Lines = [new OrderLineImportRecord { MedicineCode = "MED-0001", Quantity = 3 }]
                    }
                ]
            };

            store.Save(path, original);
            OrderImportFile loaded = store.Load<OrderImportFile>(path);

            OrderImportRecord record = Assert.Single(loaded.Orders);
            Assert.Equal(("FAR-01", "Express"), (record.PharmacyId, record.ServiceLevel));
            Assert.Equal("PL-900001", record.TrackingNumber);
            Assert.Equal(("MED-0001", 3), (record.Lines[0].MedicineCode, record.Lines[0].Quantity));
            Assert.Contains("\"farmacia\": \"FAR-01\"", File.ReadAllText(path));
        }

        [Fact]
        public void Load_MissingFile_ThrowsSpanishJsonFileException()
        {
            var exception = Assert.Throws<JsonFileException>(
                () => store.Load<OrderImportFile>(PathOf("no-existe.json")));

            Assert.StartsWith("No se pudo leer el archivo JSON: no existe el archivo", exception.Message);
        }

        [Fact]
        public void Load_MalformedJson_ThrowsSpanishJsonFileExceptionWithLine()
        {
            string path = PathOf("roto.json");
            File.WriteAllText(path, "{\n  \"pedidos\": [\n    { \"farmacia\": \"FAR-01\", \n");

            var exception = Assert.Throws<JsonFileException>(() => store.Load<OrderImportFile>(path));

            Assert.Contains("no tiene un formato JSON válido", exception.Message);
            Assert.Contains("línea", exception.Message);
        }

        [Fact]
        public void Load_NullContent_ThrowsJsonFileException()
        {
            string path = PathOf("nulo.json");
            File.WriteAllText(path, "null");

            var exception = Assert.Throws<JsonFileException>(() => store.Load<OrderImportFile>(path));
            Assert.Contains("está vacío", exception.Message);
        }

        [Fact]
        public void EmptyPathOrNullContent_AreRejected()
        {
            Assert.Throws<JsonFileException>(() => store.Load<OrderImportFile>("  "));
            Assert.Throws<JsonFileException>(() => store.Save("", new OrderImportFile()));
            Assert.Throws<ArgumentNullException>(() => store.Save<OrderImportFile>(PathOf("x.json"), null!));
        }
    }
}
