using PharmacyLogistics.Domain;

namespace PharmacyLogistics.Services
{
    /// <summary>Resultado de una importación: los pedidos que entraron al buffer y las líneas rechazadas.</summary>
    public sealed class OrderImportResult
    {
        private readonly Order[] accepted;
        private readonly ImportRejection[] rejected;

        /// <summary>Guarda copias de los aceptados y de los rechazos. Tiempo O(a + r), espacio O(a + r).</summary>
        /// <exception cref="ArgumentNullException">Si alguno de los arreglos es nulo.</exception>
        public OrderImportResult(Order[] accepted, ImportRejection[] rejected)
        {
            this.accepted = (Order[])(accepted ?? throw new ArgumentNullException(
                nameof(accepted), "El resultado necesita los pedidos aceptados.")).Clone();
            this.rejected = (ImportRejection[])(rejected ?? throw new ArgumentNullException(
                nameof(rejected), "El resultado necesita las líneas rechazadas.")).Clone();
        }

        public int AcceptedCount => accepted.Length;

        public int RejectedCount => rejected.Length;

        /// <summary>Copia de los pedidos aceptados, en el orden del archivo. Tiempo O(a), espacio O(a).</summary>
        public Order[] GetAccepted() => (Order[])accepted.Clone();

        /// <summary>Copia de los rechazos, en orden de línea. Tiempo O(r), espacio O(r).</summary>
        public ImportRejection[] GetRejected() => (ImportRejection[])rejected.Clone();
    }
}
