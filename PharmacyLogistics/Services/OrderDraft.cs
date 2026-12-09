using PharmacyLogistics.DataStructures;
using PharmacyLogistics.Domain;

namespace PharmacyLogistics.Services
{
    /// <summary>
    /// Renglones de un pedido mientras se capturan en el formulario, antes de registrarlo. Si se agrega un
    /// medicamento que ya estaba, se suman las cantidades en un solo renglón.
    /// </summary>
    public sealed class OrderDraft
    {
        private readonly LinkedSequence<OrderLine> lines = new();

        /// <summary>Número de renglones. Tiempo O(1), espacio O(1).</summary>
        public int LineCount => lines.Count;

        /// <summary>
        /// Agrega un renglón o suma la cantidad si el medicamento ya estaba. Tiempo O(r), espacio O(1).
        /// </summary>
        /// <exception cref="DomainValidationException">
        /// Si el medicamento es nulo o la cantidad no es positiva.
        /// </exception>
        public void AddLine(Medicine medicine, int quantity)
        {
            var line = new OrderLine(medicine, quantity);
            if (lines.TryFind(existing => existing.Medicine.Code == medicine.Code, out OrderLine? previous))
            {
                lines.Remove(previous);
                line = new OrderLine(medicine, previous.Quantity + quantity);
            }

            lines.Add(line);
        }

        /// <summary>Quita el renglón del medicamento indicado. Tiempo O(r), espacio O(1).</summary>
        /// <exception cref="DispatchException">Si no hay renglón con esa clave.</exception>
        public void RemoveLine(string medicineCode)
        {
            if (!lines.TryFind(line => line.Medicine.Code == medicineCode, out OrderLine? line))
            {
                throw new DispatchException("quitar el renglón", $"el pedido no tiene el medicamento {medicineCode}");
            }

            lines.Remove(line);
        }

        /// <summary>Copia de los renglones en orden de captura. Tiempo O(r), espacio O(r).</summary>
        public OrderLine[] GetLines() => lines.ToArray();

        /// <summary>Elimina todos los renglones. Tiempo O(r), espacio O(1).</summary>
        public void Clear() => lines.Clear();
    }
}
