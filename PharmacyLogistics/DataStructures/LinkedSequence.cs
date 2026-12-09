using System.Diagnostics.CodeAnalysis;

namespace PharmacyLogistics.DataStructures
{
    /// <summary>
    /// Secuencia simplemente enlazada con referencia a la cabeza y a la cola.
    /// Cada elemento vive en un nodo creado en el heap (memoria dinámica): la secuencia crece y se
    /// reduce de uno en uno, sin reservar espacio que no se usa.
    /// Espacio total: O(n), un nodo por elemento.
    /// </summary>
    /// <remarks>
    /// Invariantes:
    /// 1. Si la secuencia está vacía, <c>head</c> y <c>tail</c> son nulos y <c>Count</c> es 0.
    /// 2. Si no está vacía, <c>tail.Next</c> es nulo y recorrer desde <c>head</c> visita exactamente
    ///    <c>Count</c> nodos, terminando en <c>tail</c>.
    /// La igualdad entre elementos usa <see cref="EqualityComparer{T}.Default"/>.
    /// </remarks>
    /// <typeparam name="T">Tipo de los elementos almacenados.</typeparam>
    public sealed class LinkedSequence<T> : ISequence<T>
    {
        // La referencia a la cola permite agregar al final en O(1) sin recorrer la lista.
        private SequenceNode? head;
        private SequenceNode? tail;

        /// <inheritdoc />
        public int Count { get; private set; }

        /// <inheritdoc />
        public bool IsEmpty => Count == 0;

        /// <inheritdoc />
        public void Add(T item)
        {
            RequireItem(item);
            var node = new SequenceNode(item);
            if (tail is null)
            {
                // Caso de borde: secuencia vacía, el nuevo nodo es cabeza y cola a la vez.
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
        public void Remove(T item)
        {
            if (!TryRemove(item))
            {
                throw new ItemNotFoundException("eliminar el elemento de la secuencia");
            }
        }

        /// <inheritdoc />
        public bool TryRemove(T item)
        {
            RequireItem(item);
            if (!TryLocate(item, out SequenceNode? previous, out SequenceNode? found))
            {
                return false;
            }

            Unlink(previous, found);
            return true;
        }

        /// <inheritdoc />
        public bool Contains(T item)
        {
            RequireItem(item);
            return TryFind(candidate => AreEqual(candidate, item), out _);
        }

        /// <inheritdoc />
        public T Find(Predicate<T> match)
        {
            if (!TryFind(match, out T? item))
            {
                throw new ItemNotFoundException("encontrar un elemento que cumpla la condición");
            }

            return item;
        }

        /// <inheritdoc />
        public bool TryFind(Predicate<T> match, [MaybeNullWhen(false)] out T item)
        {
            if (match is null)
            {
                throw new ArgumentNullException(nameof(match), "La condición de búsqueda no puede ser nula.");
            }

            for (SequenceNode? current = head; current is not null; current = current.Next)
            {
                if (match(current.Item))
                {
                    item = current.Item;
                    return true;
                }
            }

            item = default;
            return false;
        }

        /// <inheritdoc />
        public T[] ToArray()
        {
            // Se devuelve una copia: quien llama nunca obtiene acceso a los nodos internos.
            var items = new T[Count];
            int index = 0;
            for (SequenceNode? current = head; current is not null; current = current.Next)
            {
                items[index++] = current.Item;
            }

            return items;
        }

        /// <inheritdoc />
        public void Clear()
        {
            // Se rompe cada enlace para que ningún nodo siga referenciando a otro ni a su elemento.
            SequenceNode? current = head;
            while (current is not null)
            {
                SequenceNode? next = current.Next;
                current.Release();
                current = next;
            }

            head = null;
            tail = null;
            Count = 0;
        }

        private bool TryLocate(T item, out SequenceNode? previous, [NotNullWhen(true)] out SequenceNode? found)
        {
            // Para desenlazar un nodo necesitamos también su anterior, porque la lista solo
            // tiene referencias hacia adelante.
            previous = null;
            found = head;
            while (found is not null && !AreEqual(found.Item, item))
            {
                previous = found;
                found = found.Next;
            }

            return found is not null;
        }

        private void Unlink(SequenceNode? previous, SequenceNode removed)
        {
            Bypass(previous, removed);

            // Si era la cola, la nueva cola es el anterior (nula si la secuencia quedó vacía).
            if (ReferenceEquals(removed, tail))
            {
                tail = previous;
            }

            removed.Release();
            Count--;
        }

        private void Bypass(SequenceNode? previous, SequenceNode removed)
        {
            // Caso 1: se elimina la cabeza (no hay anterior). Caso 2: se elimina un nodo intermedio o final.
            if (previous is null)
            {
                head = removed.Next;
            }
            else
            {
                previous.Next = removed.Next;
            }
        }

        private static bool AreEqual(T left, T right) => EqualityComparer<T>.Default.Equals(left, right);

        private static void RequireItem(T item)
        {
            if (item is null)
            {
                throw new ArgumentNullException(nameof(item), "La secuencia no admite elementos nulos.");
            }
        }

        private sealed class SequenceNode
        {
            public SequenceNode(T item)
            {
                Item = item;
            }

            public T Item { get; private set; }

            public SequenceNode? Next { get; set; }

            // Libera las referencias del nodo eliminado para no retener objetos en memoria.
            public void Release()
            {
                Item = default!;
                Next = null;
            }
        }
    }
}
