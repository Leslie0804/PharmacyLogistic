namespace PharmacyLogistics.Domain
{
    /// <summary>
    /// Lote de un medicamento: unidades con la misma fecha de caducidad. Su existencia baja al surtir pedidos
    /// (<see cref="Withdraw"/>) y se recupera si el surtido se revierte (<see cref="Restore"/>).
    /// </summary>
    public sealed class Batch
    {
        /// <summary>Crea un lote con número, caducidad y cantidad. Tiempo O(1), espacio O(1).</summary>
        /// <exception cref="DomainValidationException">Si el número está vacío o la cantidad no es positiva.
        /// </exception>
        public Batch(string batchNumber, DateOnly expirationDate, int quantity)
        {
            BatchNumber = DomainRules.RequireText(batchNumber, "número de lote");
            ExpirationDate = expirationDate;
            Quantity = (int)DomainRules.RequirePositive(quantity, "cantidad del lote");
        }

        public string BatchNumber { get; }

        public DateOnly ExpirationDate { get; }

        /// <summary>Unidades que quedan en el lote (puede llegar a cero al surtir).</summary>
        public int Quantity { get; private set; }

        private string Subject => $"existencia del lote {BatchNumber}";

        /// <summary>
        /// Indica si el lote ya caducó en la fecha dada (sigue vigente durante su día de caducidad).
        /// Tiempo O(1), espacio O(1).
        /// </summary>
        public bool IsExpiredOn(DateOnly date) => date > ExpirationDate;

        /// <summary>Descuenta unidades del lote al surtir un pedido. Tiempo O(1), espacio O(1).</summary>
        /// <exception cref="DomainValidationException">
        /// Si las unidades no son positivas o son más de las que quedan.
        /// </exception>
        public void Withdraw(int units)
        {
            DomainRules.RequirePositive(units, Subject);
            if (units > Quantity)
            {
                throw new DomainValidationException(Subject, $"solo quedan {Quantity} unidades y se piden {units}");
            }

            Quantity -= units;
        }

        /// <summary>Devuelve unidades al lote (reversión de un surtido). Tiempo O(1), espacio O(1).</summary>
        /// <exception cref="DomainValidationException">Si las unidades no son positivas.</exception>
        public void Restore(int units)
        {
            Quantity += (int)DomainRules.RequirePositive(units, Subject);
        }
    }
}
