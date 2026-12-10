namespace PharmacyLogistics.Services
{
    /// <summary>Un pedido del archivo de importación ya validado: su número de línea, su guía y sus datos.</summary>
    public sealed class OrderImportLine
    {
        /// <summary>Agrupa la línea del archivo. Tiempo O(1), espacio O(1).</summary>
        /// <exception cref="ArgumentNullException">Si la guía o el pedido son nulos.</exception>
        public OrderImportLine(int lineNumber, string trackingNumber, OrderRequest request)
        {
            LineNumber = lineNumber;
            TrackingNumber = trackingNumber ?? throw new ArgumentNullException(
                nameof(trackingNumber), "La línea importada necesita su número de guía.");
            Request = request ?? throw new ArgumentNullException(
                nameof(request), "La línea importada necesita su pedido.");
        }

        /// <summary>Posición del pedido en el archivo, empezando en 1.</summary>
        public int LineNumber { get; }

        public string TrackingNumber { get; }

        public OrderRequest Request { get; }
    }
}
