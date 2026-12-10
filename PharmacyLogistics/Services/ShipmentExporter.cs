namespace PharmacyLogistics.Services
{
    /// <summary>Exporta los pedidos despachados a un archivo JSON con el método genérico Save&lt;T&gt;.</summary>
    public sealed class ShipmentExporter
    {
        private const string InTransitText = "En camino";
        private const string DeliveredText = "Entregado";

        private readonly IJsonFileStore fileStore;

        /// <summary>Crea el exportador. Tiempo O(1), espacio O(1).</summary>
        /// <exception cref="ArgumentNullException">Si quien escribe el archivo es nulo.</exception>
        public ShipmentExporter(IJsonFileStore fileStore)
        {
            this.fileStore = fileStore ?? throw new ArgumentNullException(
                nameof(fileStore), "El exportador necesita quién escriba el archivo.");
        }

        /// <summary>Escribe los despachos en el archivo. Tiempo O(d), espacio O(d).</summary>
        /// <returns>Número de despachos exportados.</returns>
        /// <exception cref="ArgumentNullException">Si los despachos son nulos.</exception>
        /// <exception cref="JsonFileException">Si el archivo no se puede escribir.</exception>
        public int Export(string filePath, DispatchRecord[] records)
        {
            if (records is null)
            {
                throw new ArgumentNullException(nameof(records), "Se necesitan los despachos a exportar.");
            }

            var rows = new DispatchedShipmentRecord[records.Length];
            for (int index = 0; index < records.Length; index++)
            {
                rows[index] = ToRow(records[index]);
            }

            fileStore.Save(filePath, rows);
            return rows.Length;
        }

        private static DispatchedShipmentRecord ToRow(DispatchRecord record)
        {
            return new DispatchedShipmentRecord
            {
                OrderId = record.Order.Id,
                TrackingNumber = record.Package.TrackingNumber,
                Pharmacy = $"{record.Order.Pharmacy.Id} — {record.Order.Pharmacy.Name}",
                Vehicle = record.Vehicle.Plate,
                Status = record.IsDelivered ? DeliveredText : InTransitText,
                WeightKg = record.Package.WeightKg
            };
        }
    }
}
