using PharmacyLogistics.Domain;

namespace PharmacyLogistics.Services
{
    /// <summary>
    /// Pedido que entró al buffer de recepción, con su paquete y las unidades que se tomaron de cada lote.
    /// La bitácora lo guarda para poder revertir el registro o la importación.
    /// </summary>
    internal sealed class ReceivedOrder
    {
        public ReceivedOrder(Order order, Package package, BatchWithdrawal[] withdrawals)
        {
            Order = order;
            Package = package;
            Withdrawals = withdrawals;
        }

        public Order Order { get; }

        public Package Package { get; }

        public BatchWithdrawal[] Withdrawals { get; }
    }
}
