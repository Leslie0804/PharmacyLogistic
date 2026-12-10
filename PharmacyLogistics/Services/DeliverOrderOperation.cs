namespace PharmacyLogistics.Services
{
    /// <summary>
    /// Entrega de un pedido en su farmacia: el paquete pasó a "Entregado" y el vehículo quedó disponible.
    /// Deshacer: el paquete vuelve a "En camino" y el vehículo, a "En ruta" con ese paquete.
    /// </summary>
    internal sealed class DeliverOrderOperation : IReversibleOperation
    {
        private readonly DispatchService service;
        private readonly DispatchRecord record;

        /// <summary>Recuerda la entrega para poder revertirla.</summary>
        public DeliverOrderOperation(DispatchService service, DispatchRecord record)
        {
            this.service = service;
            this.record = record;
        }

        /// <inheritdoc />
        public string Description =>
            $"Entrega del pedido {record.Order.Id} en {record.Order.Pharmacy.Name} (vehículo {record.Vehicle.Plate})";

        /// <inheritdoc />
        public void Undo() => service.ReturnToRoute(record);
    }
}
