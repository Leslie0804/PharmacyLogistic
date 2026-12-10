namespace PharmacyLogistics.Services
{
    /// <summary>Línea del archivo de importación que se rechazó, con el motivo en español.</summary>
    public sealed class ImportRejection
    {
        /// <summary>
        /// Registra el rechazo de una línea (la guía puede venir vacía si el archivo no la trae). Tiempo O(1).
        /// </summary>
        /// <exception cref="ArgumentNullException">Si la guía o el motivo son nulos.</exception>
        public ImportRejection(int lineNumber, string trackingNumber, string reason)
        {
            LineNumber = lineNumber;
            TrackingNumber = trackingNumber ?? throw new ArgumentNullException(
                nameof(trackingNumber), "El rechazo necesita la guía (vacía si no la hay).");
            Reason = reason ?? throw new ArgumentNullException(nameof(reason), "El rechazo necesita su motivo.");
        }

        /// <summary>Posición del pedido en el archivo, empezando en 1.</summary>
        public int LineNumber { get; }

        public string TrackingNumber { get; }

        public string Reason { get; }
    }
}
