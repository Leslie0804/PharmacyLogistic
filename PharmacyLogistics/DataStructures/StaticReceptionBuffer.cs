using System.Diagnostics.CodeAnalysis;

namespace PharmacyLogistics.DataStructures
{
    /// <summary>
    /// Buffer de recepción ESTÁTICO: un arreglo circular de capacidad fija que se reserva completo al crearse.
    /// Espacio O(capacidad), sin importar cuántos elementos haya: en x64 cada casilla ocupa 8 bytes
    /// (una referencia), esté ocupada o no. A cambio, recibir y retirar nunca reservan memoria nueva.
    /// </summary>
    /// <remarks>
    /// Invariantes: <c>0 ≤ count ≤ capacidad</c>; los elementos en espera ocupan, en orden, las casillas
    /// <c>front, front+1, …, front+count−1</c> tomadas módulo la capacidad (por eso es "circular":
    /// al llegar al final del arreglo se continúa en la casilla 0).
    /// </remarks>
    /// <typeparam name="T">Tipo de los elementos; no se admiten nulos.</typeparam>
    public sealed class StaticReceptionBuffer<T> : IReceptionBuffer<T>
    {
        private const string StructureDescription = "el buffer estático";

        private readonly T[] slots;
        private int front;

        /// <summary>Reserva el arreglo completo. Tiempo O(capacidad), espacio O(capacidad).</summary>
        /// <exception cref="ArgumentOutOfRangeException">Si la capacidad no es mayor que cero.</exception>
        public StaticReceptionBuffer(int capacity)
        {
            if (capacity <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(capacity), capacity, "La capacidad del buffer estático debe ser mayor que cero.");
            }

            slots = new T[capacity];
        }

        /// <summary>Número máximo de elementos. Tiempo O(1), espacio O(1).</summary>
        public int Capacity => slots.Length;

        /// <inheritdoc />
        public int Count { get; private set; }

        /// <inheritdoc />
        public bool IsEmpty => Count == 0;

        /// <inheritdoc />
        public bool IsFull => Count == slots.Length;

        /// <inheritdoc />
        public void Receive(T item)
        {
            if (item is null)
            {
                throw new ArgumentNullException(nameof(item), "El buffer estático no admite elementos nulos.");
            }

            if (IsFull)
            {
                throw new BufferFullException(Capacity);
            }

            // La casilla libre siguiente está "count" posiciones después del frente, dando la vuelta.
            slots[(front + Count) % slots.Length] = item;
            Count++;
        }

        /// <inheritdoc />
        public T TakeNext()
        {
            if (!TryTakeNext(out T? item))
            {
                throw new EmptyStructureException("retirar el siguiente elemento", StructureDescription);
            }

            return item;
        }

        /// <inheritdoc />
        public bool TryTakeNext([MaybeNullWhen(false)] out T item)
        {
            if (IsEmpty)
            {
                item = default;
                return false;
            }

            item = slots[front];

            // Se limpia la casilla para no retener el objeto: el arreglo no lo mantendrá vivo.
            slots[front] = default!;
            front = (front + 1) % slots.Length;
            Count--;
            return true;
        }

        /// <inheritdoc />
        public bool CanReceive(int count)
        {
            if (count < 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(count), count, "La cantidad de elementos por recibir no puede ser negativa.");
            }

            return count <= slots.Length - Count;
        }

        /// <inheritdoc />
        public T[] ToArray()
        {
            // Se recorre desde el frente dando la vuelta al arreglo, igual que al retirar.
            var items = new T[Count];
            for (int offset = 0; offset < Count; offset++)
            {
                items[offset] = slots[(front + offset) % slots.Length];
            }

            return items;
        }
    }
}
