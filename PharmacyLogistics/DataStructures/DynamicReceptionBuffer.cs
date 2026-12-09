using System.Diagnostics.CodeAnalysis;

namespace PharmacyLogistics.DataStructures
{
    /// <summary>
    /// Buffer de recepción DINÁMICO: una cola de nodos enlazados que reserva un nodo por cada elemento recibido
    /// y lo libera al retirarlo. Espacio O(n), solo por los elementos presentes, sin límite de capacidad.
    /// Cada nodo cuesta más que una casilla de arreglo (en x64, unos 32 bytes: encabezado del objeto,
    /// referencia al elemento y referencia al siguiente), pero no se reserva espacio que no se use.
    /// </summary>
    /// <remarks>
    /// Invariantes: si está vacío, <c>head</c> y <c>tail</c> son nulos; si no, se sale por <c>head</c>
    /// (el más antiguo) y se entra por <c>tail</c> (el más reciente), y <c>tail.Next</c> es nulo.
    /// </remarks>
    /// <typeparam name="T">Tipo de los elementos; no se admiten nulos.</typeparam>
    public sealed class DynamicReceptionBuffer<T> : IReceptionBuffer<T>
    {
        private const string StructureDescription = "el buffer dinámico";

        private BufferNode? head;
        private BufferNode? tail;

        /// <inheritdoc />
        public int Count { get; private set; }

        /// <inheritdoc />
        public bool IsEmpty => Count == 0;

        /// <summary>Siempre es <c>false</c>: el buffer dinámico crece mientras haya memoria.</summary>
        public bool IsFull => false;

        /// <inheritdoc />
        public void Receive(T item)
        {
            if (item is null)
            {
                throw new ArgumentNullException(nameof(item), "El buffer dinámico no admite elementos nulos.");
            }

            var node = new BufferNode(item);
            if (tail is null)
            {
                head = node;
            }
            else
            {
                tail.Next = node;
            }

            tail = node;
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
            if (head is null)
            {
                item = default;
                return false;
            }

            item = DetachHead(head);
            return true;
        }

        /// <summary>Siempre es <c>true</c> para una cantidad válida: el buffer dinámico no tiene límite.</summary>
        /// <exception cref="ArgumentOutOfRangeException">Si <paramref name="count"/> es negativo.</exception>
        public bool CanReceive(int count)
        {
            if (count < 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(count), count, "La cantidad de elementos por recibir no puede ser negativa.");
            }

            return true;
        }

        /// <inheritdoc />
        public T[] ToArray()
        {
            var items = new T[Count];
            int index = 0;
            for (BufferNode? current = head; current is not null; current = current.Next)
            {
                items[index++] = current.Item;
            }

            return items;
        }

        private T DetachHead(BufferNode taken)
        {
            T item = taken.Item;
            head = taken.Next;

            // Caso de borde: si se retiró el último elemento, la cola también queda vacía.
            if (head is null)
            {
                tail = null;
            }

            taken.Release();
            Count--;
            return item;
        }

        private sealed class BufferNode
        {
            public BufferNode(T item)
            {
                Item = item;
            }

            public T Item { get; private set; }

            public BufferNode? Next { get; set; }

            // Libera las referencias del nodo retirado para que el recolector de basura pueda reclamarlo.
            public void Release()
            {
                Item = default!;
                Next = null;
            }
        }
    }
}
