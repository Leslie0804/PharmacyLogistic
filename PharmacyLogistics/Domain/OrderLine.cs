namespace PharmacyLogistics.Domain
{
    /// <summary>Renglón de un pedido: un medicamento y la cantidad solicitada.</summary>
    public sealed class OrderLine
    {
        /// <summary>Crea un renglón de pedido. Tiempo O(1), espacio O(1).</summary>
        /// <exception cref="DomainValidationException">
        /// Si el medicamento es nulo o la cantidad no es positiva.
        /// </exception>
        public OrderLine(Medicine medicine, int quantity)
        {
            Medicine = DomainRules.RequireNotNull(medicine, "medicamento del renglón");
            Quantity = (int)DomainRules.RequirePositive(quantity, "cantidad del renglón");
        }

        public Medicine Medicine { get; }

        public int Quantity { get; }

        public StorageType StorageType => Medicine.StorageType;

        public double WeightKg => Medicine.WeightKg * Quantity;
    }
}
