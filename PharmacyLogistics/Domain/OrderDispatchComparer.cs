namespace PharmacyLogistics.Domain
{
    /// <summary>
    /// Orden de despacho (RN-08): primero la mayor <see cref="DispatchPriority"/> y, a igual prioridad, el pedido
    /// más antiguo (menor <see cref="Order.ArrivalSequence"/>). Sigue la convención de
    /// <c>BinaryHeapPriorityQueue</c>: <c>Compare(a, b) &gt; 0</c> significa que <c>a</c> se despacha antes.
    /// </summary>
    /// <remarks>
    /// La prioridad se calcula con el contenido del pedido; por eso un pedido no debe cambiar sus renglones
    /// mientras está en la cola, o el heap perdería su invariante.
    /// </remarks>
    public sealed class OrderDispatchComparer : IComparer<Order>
    {
        /// <summary>Compara dos pedidos. Tiempo O(r) por el cálculo de la prioridad, espacio O(1).</summary>
        /// <exception cref="ArgumentNullException">Si alguno de los pedidos es nulo.</exception>
        public int Compare(Order? first, Order? second)
        {
            if (first is null || second is null)
            {
                throw new ArgumentNullException(
                    first is null ? nameof(first) : nameof(second), "No se puede comparar un pedido nulo.");
            }

            int byPriority = first.DispatchPriority.CompareTo(second.DispatchPriority);
            if (byPriority != 0)
            {
                return byPriority;
            }

            // Desempate por antigüedad: el de menor orden de llegada "gana", por eso se invierte la comparación.
            return second.ArrivalSequence.CompareTo(first.ArrivalSequence);
        }
    }
}
