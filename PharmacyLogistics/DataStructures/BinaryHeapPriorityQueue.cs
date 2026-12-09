using System.Diagnostics.CodeAnalysis;

namespace PharmacyLogistics.DataStructures
{
    /// <summary>
    /// Cola de prioridad implementada como heap binario sobre un arreglo <c>T[]</c> que crece de forma manual.
    /// Sale primero el elemento "mayor" según el comparador: <c>Compare(a, b) &gt; 0</c> significa que
    /// <c>a</c> tiene más prioridad que <c>b</c>.
    /// Espacio O(n) (el arreglo puede tener hasta el doble de casillas que elementos).
    /// </summary>
    /// <remarks>
    /// Representación: el árbol se guarda por niveles en el arreglo. Para la posición <c>i</c>:
    /// padre = <c>(i − 1) / 2</c>, hijo izquierdo = <c>2i + 1</c>, hijo derecho = <c>2i + 2</c>.
    /// Invariante del heap: ningún hijo tiene más prioridad que su padre; por eso la raíz (posición 0)
    /// siempre es el elemento de mayor prioridad. Las casillas desde <c>Count</c> en adelante están vacías.
    /// </remarks>
    /// <typeparam name="T">Tipo de los elementos; no se admiten nulos.</typeparam>
    public sealed class BinaryHeapPriorityQueue<T> : IPriorityQueue<T>
    {
        private const int DefaultCapacity = 16;
        private const string StructureDescription = "la cola de prioridad";

        private readonly IComparer<T> comparer;
        private T[] items;

        /// <summary>Crea una cola vacía. Tiempo O(1), espacio O(1).</summary>
        /// <exception cref="ArgumentNullException">Si el comparador es nulo.</exception>
        public BinaryHeapPriorityQueue(IComparer<T> comparer)
            : this(comparer, DefaultCapacity)
        {
        }

        /// <summary>Crea una cola vacía con capacidad inicial. Tiempo O(capacidad), espacio O(capacidad).</summary>
        /// <exception cref="ArgumentNullException">Si el comparador es nulo.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Si la capacidad no es mayor que cero.</exception>
        public BinaryHeapPriorityQueue(IComparer<T> comparer, int initialCapacity)
        {
            this.comparer = RequireComparer(comparer);
            if (initialCapacity <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(initialCapacity), initialCapacity,
                    "La capacidad inicial de la cola debe ser mayor que cero.");
            }

            items = new T[initialCapacity];
        }

        /// <summary>
        /// Crea la cola con todos los elementos de una vez usando el heapify de Floyd.
        /// Tiempo O(n) (más rápido que n inserciones, que cuestan O(n log n)), espacio O(n).
        /// </summary>
        /// <exception cref="ArgumentNullException">Si el comparador, el arreglo o algún elemento son nulos.</exception>
        public BinaryHeapPriorityQueue(IComparer<T> comparer, T[] initialItems)
        {
            this.comparer = RequireComparer(comparer);
            items = CopyItems(initialItems);
            Count = initialItems.Length;
            BuildHeap();
        }

        /// <inheritdoc />
        public int Count { get; private set; }

        /// <inheritdoc />
        public bool IsEmpty => Count == 0;

        /// <inheritdoc />
        public void Enqueue(T item)
        {
            RequireItem(item);
            if (Count == items.Length)
            {
                Grow();
            }

            // El nuevo elemento entra en la primera casilla libre (la última hoja) y sube hasta su lugar.
            items[Count] = item;
            SiftUp(Count);
            Count++;
        }

        /// <inheritdoc />
        public T Dequeue()
        {
            if (!TryDequeue(out T? item))
            {
                throw new EmptyStructureException("extraer el elemento de mayor prioridad", StructureDescription);
            }

            return item;
        }

        /// <inheritdoc />
        public bool TryDequeue([MaybeNullWhen(false)] out T item)
        {
            if (IsEmpty)
            {
                item = default;
                return false;
            }

            item = items[0];
            RemoveAt(0);
            return true;
        }

        /// <inheritdoc />
        public T Peek()
        {
            if (IsEmpty)
            {
                throw new EmptyStructureException("consultar el elemento de mayor prioridad", StructureDescription);
            }

            return items[0];
        }

        /// <inheritdoc />
        public bool TryRemove(T item)
        {
            RequireItem(item);
            int index = IndexOf(item);
            if (index < 0)
            {
                return false;
            }

            RemoveAt(index);
            return true;
        }

        /// <inheritdoc />
        public T[] ToArray()
        {
            // Se extrae de una COPIA del heap: así el resultado sale en orden de prioridad y la cola
            // original no cambia. Cada extracción de la copia cuesta O(log n).
            var copy = new BinaryHeapPriorityQueue<T>(comparer, items, Count);
            var ordered = new T[Count];
            for (int position = 0; position < ordered.Length; position++)
            {
                ordered[position] = copy.Dequeue();
            }

            return ordered;
        }

        // Constructor privado para ToArray: copia las primeras "count" casillas, que ya cumplen el invariante.
        private BinaryHeapPriorityQueue(IComparer<T> comparer, T[] heapItems, int count)
        {
            this.comparer = comparer;
            items = new T[Math.Max(count, 1)];
            for (int index = 0; index < count; index++)
            {
                items[index] = heapItems[index];
            }

            Count = count;
        }

        // Heapify de Floyd: las hojas (la mitad final del arreglo) ya son heaps de un elemento; basta con
        // hundir cada nodo interno, del último padre hacia la raíz. La suma de alturas es O(n).
        private void BuildHeap()
        {
            for (int index = Count / 2 - 1; index >= 0; index--)
            {
                SiftDown(index);
            }
        }

        // Quita la posición indicada: la ocupa el último elemento y se reacomoda hacia arriba o hacia abajo.
        private void RemoveAt(int index)
        {
            int last = Count - 1;
            items[index] = items[last];
            items[last] = default!;
            Count--;
            if (index < Count)
            {
                Restore(index);
            }
        }

        private void Restore(int index)
        {
            if (index > 0 && HasHigherPriority(items[index], items[Parent(index)]))
            {
                SiftUp(index);
            }
            else
            {
                SiftDown(index);
            }
        }

        // Sube el elemento mientras tenga más prioridad que su padre. O(log n): a lo más la altura del árbol.
        private void SiftUp(int index)
        {
            while (index > 0 && HasHigherPriority(items[index], items[Parent(index)]))
            {
                Swap(index, Parent(index));
                index = Parent(index);
            }
        }

        // Baja el elemento mientras alguno de sus hijos tenga más prioridad. O(log n).
        private void SiftDown(int index)
        {
            int highest = SelectHighest(index);
            while (highest != index)
            {
                Swap(index, highest);
                index = highest;
                highest = SelectHighest(index);
            }
        }

        // Devuelve, entre el nodo y sus dos hijos, la posición del de mayor prioridad.
        private int SelectHighest(int index)
        {
            int highest = index;
            int left = 2 * index + 1;
            int right = left + 1;
            if (left < Count && HasHigherPriority(items[left], items[highest]))
            {
                highest = left;
            }

            if (right < Count && HasHigherPriority(items[right], items[highest]))
            {
                highest = right;
            }

            return highest;
        }

        private int IndexOf(T item)
        {
            for (int index = 0; index < Count; index++)
            {
                if (EqualityComparer<T>.Default.Equals(items[index], item))
                {
                    return index;
                }
            }

            return -1;
        }

        // Redimensionado manual: arreglo del doble de tamaño y copia casilla por casilla. O(n), pero ocurre
        // pocas veces, por lo que Enqueue cuesta O(log n) amortizado.
        private void Grow()
        {
            var larger = new T[items.Length * 2];
            for (int index = 0; index < Count; index++)
            {
                larger[index] = items[index];
            }

            items = larger;
        }

        private void Swap(int first, int second) => (items[first], items[second]) = (items[second], items[first]);

        private bool HasHigherPriority(T candidate, T other) => comparer.Compare(candidate, other) > 0;

        private static int Parent(int index) => (index - 1) / 2;

        private static IComparer<T> RequireComparer(IComparer<T> comparer)
        {
            return comparer ?? throw new ArgumentNullException(
                nameof(comparer), "La cola de prioridad necesita un comparador para ordenar sus elementos.");
        }

        private static T[] CopyItems(T[] source)
        {
            if (source is null)
            {
                throw new ArgumentNullException(nameof(source), "El arreglo inicial de la cola no puede ser nulo.");
            }

            var copy = new T[Math.Max(source.Length, DefaultCapacity)];
            for (int index = 0; index < source.Length; index++)
            {
                RequireItem(source[index]);
                copy[index] = source[index];
            }

            return copy;
        }

        private static void RequireItem(T item)
        {
            if (item is null)
            {
                throw new ArgumentNullException(nameof(item), "La cola de prioridad no admite elementos nulos.");
            }
        }
    }
}
