using PharmacyLogistics.Domain;

namespace PharmacyLogistics.Services
{
    /// <summary>Exporta pedidos al mismo formato JSON que acepta OrderImportService.</summary>
    public sealed class OrderExporter
    {
        private readonly IJsonFileStore fileStore;

        public OrderExporter(IJsonFileStore fileStore)
        {
            this.fileStore = fileStore ?? throw new ArgumentNullException(
                nameof(fileStore), "El exportador necesita quién escriba el archivo.");
        }

        /// <summary>Escribe todos los paquetes como pedidos y devuelve cuántos se exportaron.</summary>
        public int Export(string filePath, Package[] packages)
        {
            if (packages is null)
            {
                throw new ArgumentNullException(nameof(packages), "Se necesitan los pedidos a exportar.");
            }

            var orders = new OrderImportRecord[packages.Length];
            for (int index = 0; index < packages.Length; index++)
            {
                orders[index] = ToRecord(packages[index]);
            }

            fileStore.Save(filePath, new OrderImportFile { Orders = orders });
            return orders.Length;
        }

        private static OrderImportRecord ToRecord(Package package)
        {
            Order order = package.Order;
            var lines = order.GetLines();
            var importedLines = new OrderLineImportRecord[lines.Length];
            for (int index = 0; index < lines.Length; index++)
            {
                importedLines[index] = new OrderLineImportRecord
                {
                    MedicineCode = lines[index].Medicine.Code,
                    Quantity = lines[index].Quantity
                };
            }

            return new OrderImportRecord
            {
                PharmacyId = order.Pharmacy.Id,
                ServiceLevel = order.ServiceLevel == ServiceLevel.Express ? "Express" : "Estándar",
                TrackingNumber = package.TrackingNumber,
                Lines = importedLines
            };
        }
    }
}
