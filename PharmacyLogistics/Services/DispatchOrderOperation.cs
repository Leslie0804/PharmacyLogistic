namespace PharmacyLogistics.Services
{
    /// <summary>
    /// Despacho de un pedido en un vehículo. Deshacer: descargar el vehículo y devolver el pedido a la cola.
    /// </summary>
    internal sealed class DispatchOrderOperation : IReversibleOperation
    {
        private readonly DispatchService service;
        private readonly DispatchRecord record;

        /// <summary>Recuerda el despacho para poder regresar el pedido a la cola.</summary>
        public DispatchOrderOperation(DispatchService service, DispatchRecord record)
        {
            this.service = service;
            this.record = record;
        }

        public string Description => $"Despacho del pedido {record.Order.Id} en el vehículo {record.Vehicle.Plate}";

        /// <inheritdoc />
        public void Undo() => service.ReturnToQueue(record);
    }
}
