using System.Diagnostics.CodeAnalysis;

namespace PharmacyLogistics.DataStructures
{
    /// <summary>
    /// Pila enlazada (último en entrar, primero en salir). Cada elemento vive en un nodo que apunta al de abajo;
    /// la pila solo guarda la referencia a la cima. Espacio O(n), un nodo por elemento.
    /// </summary>
    /// <remarks>
    /// Invariante: si la pila está vacía, <c>top</c> es nulo y <c>Count</c> es 0; si no, recorrer desde
    /// <c>top</c> por <c>Below</c> visita exactamente <c>Count</c> nodos, del más reciente al más antiguo.
    /// </remarks>
    /// <typeparam name="T">Tipo de los elementos; no se admiten nulos.</typeparam>
    public sealed class LinkedStack<T> : IStack<T>
    {
        private const string StructureDescription = "la pila";

        private StackNode? top;

        /// <inheritdoc />
        public int Count { get; private set; }

        /// <inheritdoc />
        public bool IsEmpty => Count == 0;

        /// <inheritdoc />
        public void Push(T item)
        {
            if (item is null)
            {
                throw new ArgumentNullException(nameof(item), "La pila no admite elementos nulos.");
            }

            // El nuevo nodo apunta a la cima anterior y se convierte en la nueva cima.
            top = new StackNode(item, top);
            Count++;
        }

        /// <inheritdoc />
        public T Pop()
        {
            if (!TryPop(out T? item))
            {
                throw new EmptyStructureException("retirar el elemento de la cima", StructureDescription);
            }

            return item;
        }

        /// <inheritdoc />
        public bool TryPop([MaybeNullWhen(false)] out T item)
        {
            if (top is null)
            {
                item = default;
                return false;
            }

            StackNode removed = top;
            item = removed.Item;
            top = removed.Below;

            // Se liberan las referencias del nodo retirado para que el recolector de basura lo reclame.
            removed.Release();
            Count--;
            return true;
        }

        /// <inheritdoc />
        public T Peek()
        {
            if (top is null)
            {
                throw new EmptyStructureException("consultar el elemento de la cima", StructureDescription);
            }

            return top.Item;
        }

        /// <inheritdoc />
        public T[] ToArray()
        {
            var items = new T[Count];
            int index = 0;
            for (StackNode? current = top; current is not null; current = current.Below)
            {
                items[index++] = current.Item;
            }

            return items;
        }

        private sealed class StackNode
        {
            public StackNode(T item, StackNode? below)
            {
                Item = item;
                Below = below;
            }

            public T Item { get; private set; }

            public StackNode? Below { get; private set; }

            public void Release()
            {
                Item = default!;
                Below = null;
            }
        }
    }
}
