using PharmacyLogistics.Domain;

namespace PharmacyLogistics.Services
{
    /// <summary>
    /// Registro de un pedido en el buffer de recepción. Deshacer: retirarlo del buffer, devolver la existencia a
    /// sus lotes y regresar los contadores de numeración.
    /// </summary>
    internal sealed class RegisterOrderOperation : IReversibleOperation
    {
        private readonly DispatchService service;
        private readonly ReceivedOrder received;
        private readonly NumberingState numberingBefore;

        /// <summary>Recuerda el pedido registrado y la numeración previa para poder revertirlo.</summary>
        public RegisterOrderOperation(DispatchService service, ReceivedOrder received, NumberingState numberingBefore)
        {
            this.service = service;
            this.received = received;
            this.numberingBefore = numberingBefore;
        }

        /// <inheritdoc />
        public string Description =>
            $"Registro del pedido {received.Order.Id} ({FormatServiceLevel(received.Order.ServiceLevel)})";

        /// <inheritdoc />
        public void Undo() => service.WithdrawReceived([received], numberingBefore);

        private static string FormatServiceLevel(ServiceLevel serviceLevel)
        {
            return serviceLevel == ServiceLevel.Express ? "Express" : "Estándar";
        }
    }
}
