using PharmacyLogistics.DataStructures;
using PharmacyLogistics.Domain;

namespace PharmacyLogistics.Services
{
    /// <summary>
    /// Surtido FEFO (First Expired, First Out): cada renglón se surte tomando primero el lote que caduca antes.
    /// Los lotes caducados en la fecha de surtido no se tocan.
    /// </summary>
    /// <remarks>
    /// Es atómico: primero comprueba que todos los medicamentos alcancen (sumando los renglones repetidos del mismo
    /// medicamento) y solo entonces descuenta. Si algo no alcanza, lanza la excepción sin modificar ningún lote.
    /// </remarks>
    public sealed class FefoStockAllocator : IStockAllocator
    {
        /// <summary>Crea la política con la fecha en la que se surte (decide qué lotes están caducados).</summary>
        public FefoStockAllocator(DateOnly dispatchDate)
        {
            DispatchDate = dispatchDate;
        }

        public DateOnly DispatchDate { get; }

        /// <summary>
        /// Surte los renglones en orden FEFO. Tiempo O(r² + r·b²), espacio O(r·b), r = renglones, b = lotes por
        /// medicamento (pocos).
        /// </summary>
        /// <exception cref="ArgumentNullException">Si los renglones son nulos.</exception>
        /// <exception cref="DispatchException">Si algún medicamento no tiene existencia vigente suficiente.</exception>
        public BatchWithdrawal[] Withdraw(OrderLine[] lines)
        {
            _ = lines ?? throw new ArgumentNullException(nameof(lines), "Se necesitan los renglones a surtir.");
            EnsureEnoughStock(lines);
            var withdrawals = new LinkedSequence<BatchWithdrawal>();
            foreach (OrderLine line in lines)
            {
                WithdrawLine(line, withdrawals);
            }

            return withdrawals.ToArray();
        }

        /// <summary>Devuelve las unidades a sus lotes. Tiempo O(w), espacio O(1).</summary>
        /// <exception cref="ArgumentNullException">Si el surtido es nulo.</exception>
        public void Restore(BatchWithdrawal[] withdrawals)
        {
            _ = withdrawals ?? throw new ArgumentNullException(
                nameof(withdrawals), "Se necesita el surtido a devolver.");
            foreach (BatchWithdrawal withdrawal in withdrawals)
            {
                withdrawal.Batch.Restore(withdrawal.Quantity);
            }
        }

        // Cada medicamento se revisa una sola vez (en su primer renglón) con la suma de todos sus renglones.
        private void EnsureEnoughStock(OrderLine[] lines)
        {
            for (int index = 0; index < lines.Length; index++)
            {
                Medicine medicine = lines[index].Medicine;
                if (IndexOfFirstLine(lines, medicine) != index)
                {
                    continue;
                }

                int requested = TotalRequested(lines, medicine);
                int available = medicine.AvailableStockOn(DispatchDate);
                if (requested > available)
                {
                    throw new DispatchException(
                        "surtir el pedido",
                        $"no hay existencia vigente suficiente de {medicine.Code} ({medicine.GenericName}): " +
                        $"se piden {requested} y hay {available}");
                }
            }
        }

        private void WithdrawLine(OrderLine line, LinkedSequence<BatchWithdrawal> withdrawals)
        {
            int pending = line.Quantity;
            foreach (Batch batch in line.Medicine.GetBatchesInFefoOrder(DispatchDate))
            {
                if (pending == 0)
                {
                    return;
                }

                int taken = Math.Min(pending, batch.Quantity);
                batch.Withdraw(taken);
                withdrawals.Add(new BatchWithdrawal(line.Medicine, batch, taken));
                pending -= taken;
            }
        }

        private static int IndexOfFirstLine(OrderLine[] lines, Medicine medicine)
        {
            int index = 0;
            while (!ReferenceEquals(lines[index].Medicine, medicine))
            {
                index++;
            }

            return index;
        }

        private static int TotalRequested(OrderLine[] lines, Medicine medicine)
        {
            int total = 0;
            foreach (OrderLine line in lines)
            {
                total += ReferenceEquals(line.Medicine, medicine) ? line.Quantity : 0;
            }

            return total;
        }
    }
}
