using PharmacyLogistics.Domain;

namespace PharmacyLogistics.Services
{
    /// <summary>Datos de un pedido por registrar: farmacia, nivel de servicio y renglones.</summary>
    public sealed class OrderRequest
    {
        /// <summary>Agrupa los datos del pedido. Tiempo O(1), espacio O(1).</summary>
        /// <exception cref="ArgumentNullException">Si la farmacia o los renglones son nulos.</exception>
        public OrderRequest(DistributionNode pharmacy, ServiceLevel serviceLevel, OrderLine[] lines)
            : this(pharmacy, pharmacy, serviceLevel, lines)
        {
        }

        public OrderRequest(DistributionNode origin, DistributionNode pharmacy, ServiceLevel serviceLevel, OrderLine[] lines)
        {
            Origin = origin ?? throw new ArgumentNullException(nameof(origin), "El pedido necesita un origen.");
            Pharmacy = pharmacy ?? throw new ArgumentNullException(nameof(pharmacy), "El pedido necesita su farmacia.");
            ServiceLevel = serviceLevel;
            Lines = lines ?? throw new ArgumentNullException(nameof(lines), "El pedido necesita sus renglones.");
        }

        public DistributionNode Pharmacy { get; }

        public DistributionNode Origin { get; }

        public ServiceLevel ServiceLevel { get; }

        public OrderLine[] Lines { get; }
    }
}
