using PharmacyLogistics.Domain;
using PharmacyLogistics.Services;
using PharmacyLogistics.Tests.Domain;

namespace PharmacyLogistics.Tests.Services
{
    public sealed class OrderExporterTests : IDisposable
    {
        private readonly string folder =
            Path.Combine(Path.GetTempPath(), "PharmacyLogisticsTests", Guid.NewGuid().ToString("N"));

        public OrderExporterTests() => Directory.CreateDirectory(folder);

        public void Dispose() => Directory.Delete(folder, recursive: true);

        [Fact]
        public void Export_WritesOrdersInImportableJsonFormat()
        {
            string path = Path.Combine(folder, "pedidos.json");
            Package package = TestEntities.CreatePackage("PL-900001", 0.5, StorageType.Ambient);

            int count = new OrderExporter(new JsonFileStore()).Export(path, [package]);
            OrderImportRecord record = Assert.Single(new JsonFileStore().Load<OrderImportFile>(path).Orders);

            Assert.Equal(1, count);
            Assert.Equal(("FAR-01", "Estándar", "PL-900001"),
                (record.PharmacyId, record.ServiceLevel, record.TrackingNumber));
            Assert.Equal(("MED-X", 1), (record.Lines[0].MedicineCode, record.Lines[0].Quantity));
        }
    }
}
