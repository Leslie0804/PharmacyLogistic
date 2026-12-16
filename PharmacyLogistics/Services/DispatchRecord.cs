using PharmacyLogistics.Domain;

namespace PharmacyLogistics.Services
{
    /// <summary>
    /// Pedido despachado: su paquete, el vehículo en el que se cargó y si ya se entregó en la farmacia.
    /// </summary>
    public sealed class DispatchRecord
    {
        private readonly DistributionNode[] route;
        /// <summary>Registra qué paquete se cargó en qué vehículo. Tiempo O(1), espacio O(1).</summary>
        /// <exception cref="ArgumentNullException">Si el paquete o el vehículo son nulos.</exception>
        public DispatchRecord(Package package, Vehicle vehicle, DistributionNode[]? route = null)
        {
            Package = package ?? throw new ArgumentNullException(nameof(package), "El despacho necesita un paquete.");
            Vehicle = vehicle ?? throw new ArgumentNullException(nameof(vehicle), "El despacho necesita un vehículo.");
            this.route = route is null ? [Package.Order.Origin, Package.Destination] : (DistributionNode[])route.Clone();
        }

        public Package Package { get; }

        public Vehicle Vehicle { get; }

        public DistributionNode[] Route => (DistributionNode[])route.Clone();

        public Order Order => Package.Order;

        /// <summary>Indica si el paquete ya se entregó. Solo lo cambia <see cref="DispatchService"/>.</summary>
        public bool IsDelivered { get; private set; }

        /// <summary>En camino mientras no se entrega; Entregado después.</summary>
        public ShipmentStatus Status => IsDelivered ? ShipmentStatus.Delivered : ShipmentStatus.InTransit;

        internal void MarkDelivered() => IsDelivered = true;

        internal void MarkInTransit() => IsDelivered = false;
    }
}
