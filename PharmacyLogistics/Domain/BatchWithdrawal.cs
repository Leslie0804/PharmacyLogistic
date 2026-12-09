namespace PharmacyLogistics.Domain
{
    /// <summary>
    /// Unidades que se tomaron de un lote al surtir un pedido. Se guardan para poder devolverlas al mismo lote
    /// si el registro del pedido se revierte.
    /// </summary>
    public sealed class BatchWithdrawal
    {
        /// <summary>Registra que se tomaron unidades de un lote. Tiempo O(1), espacio O(1).</summary>
        /// <exception cref="DomainValidationException">Si falta el medicamento o el lote, o la cantidad no es positiva.
        /// </exception>
        public BatchWithdrawal(Medicine medicine, Batch batch, int quantity)
        {
            Medicine = DomainRules.RequireNotNull(medicine, "medicamento surtido");
            Batch = DomainRules.RequireNotNull(batch, "lote surtido");
            Quantity = (int)DomainRules.RequirePositive(quantity, "cantidad surtida del lote");
        }

        public Medicine Medicine { get; }

        public Batch Batch { get; }

        public int Quantity { get; }
    }
}
