namespace PharmacyLogistics.Services
{
    /// <summary>
    /// Importación de pedidos desde un archivo JSON: todos los pedidos aceptados entraron al buffer de recepción.
    /// Deshacer: retirarlos todos, devolver la existencia a sus lotes y regresar los contadores.
    /// </summary>
    internal sealed class ImportOrdersOperation : IReversibleOperation
    {
        private readonly DispatchService service;
        private readonly ReceivedOrder[] received;
        private readonly NumberingState numberingBefore;

        /// <summary>Recuerda los pedidos importados y la numeración previa para revertir la importación.</summary>
        public ImportOrdersOperation(DispatchService service, ReceivedOrder[] received, NumberingState numberingBefore)
        {
            this.service = service;
            this.received = received;
            this.numberingBefore = numberingBefore;
        }

        /// <inheritdoc />
        public string Description => $"Importación de {received.Length} pedido(s) desde JSON";

        /// <inheritdoc />
        public void Undo() => service.WithdrawReceived(received, numberingBefore);
    }
}
