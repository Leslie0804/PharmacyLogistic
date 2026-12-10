using PharmacyLogistics.Domain;

namespace PharmacyLogistics.Services
{
    /// <summary>
    /// Política de surtido de existencias: decide de qué lotes se toman las unidades de un pedido y sabe
    /// devolverlas. <see cref="DispatchService"/> depende de esta interfaz, no de una política concreta (DIP).
    /// </summary>
    public interface IStockAllocator
    {
        /// <summary>
        /// Surte todos los renglones o ninguno: si algún medicamento no tiene existencia suficiente, lanza una
        /// excepción sin descontar nada.
        /// </summary>
        /// <returns>Las unidades tomadas de cada lote, para poder devolverlas.</returns>
        /// <exception cref="DispatchException">Si la existencia no alcanza.</exception>
        BatchWithdrawal[] Withdraw(OrderLine[] lines);

        /// <summary>Devuelve a sus lotes las unidades de un surtido anterior.</summary>
        void Restore(BatchWithdrawal[] withdrawals);
    }
}
