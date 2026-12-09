using System.Diagnostics.CodeAnalysis;

namespace PharmacyLogistics.DataStructures
{
    /// <summary>
    /// Árbol binario de búsqueda (ABB) con claves únicas. Cada nodo tiene una clave, un valor y dos hijos.
    /// Insertar, buscar y eliminar son iterativos y cuestan O(h): O(log n) si el árbol está balanceado y O(n)
    /// si degenera en una lista. Espacio O(n), un nodo por par.
    /// </summary>
    /// <remarks>
    /// Invariante: para todo nodo, las claves de su subárbol izquierdo son menores y las de su subárbol derecho
    /// son mayores (según el comparador). Por eso el recorrido in-order (izquierdo, nodo, derecho) entrega las
    /// claves ordenadas. Los recorridos usan la pila propia <see cref="LinkedStack{T}"/> en lugar de recursión,
    /// para que un árbol degenerado de 100,000 nodos no desborde la pila de llamadas.
    /// </remarks>
    /// <typeparam name="TKey">Tipo de la clave; no se admiten nulas.</typeparam>
    /// <typeparam name="TValue">Tipo del valor.</typeparam>
    public sealed class BinarySearchTree<TKey, TValue> : ISearchTree<TKey, TValue>
    {
        private const string StructureDescription = "el árbol binario de búsqueda";

        private readonly IComparer<TKey> comparer;
        private TreeNode? root;

        /// <summary>Crea un árbol vacío. Tiempo O(1), espacio O(1).</summary>
        /// <exception cref="ArgumentNullException">Si el comparador es nulo.</exception>
        public BinarySearchTree(IComparer<TKey> comparer)
        {
            this.comparer = comparer ?? throw new ArgumentNullException(
                nameof(comparer), "El árbol binario de búsqueda necesita un comparador de claves.");
        }

        /// <inheritdoc />
        public int Count { get; private set; }

        /// <summary>Clave de la raíz. Tiempo O(1), espacio O(1).</summary>
        /// <exception cref="EmptyStructureException">Si el árbol está vacío.</exception>
        public TKey RootKey => root is null
            ? throw new EmptyStructureException("consultar la raíz", StructureDescription)
            : root.Key;

        /// <inheritdoc />
        public int Height
        {
            get
            {
                // Recorrido en profundidad con pila propia, guardando el nivel de cada nodo.
                var pending = new LinkedStack<NodeAtLevel>();
                PushIfPresent(pending, root, 1);
                int height = 0;
                while (pending.TryPop(out NodeAtLevel entry))
                {
                    height = Math.Max(height, entry.Level);
                    PushIfPresent(pending, entry.Node.Left, entry.Level + 1);
                    PushIfPresent(pending, entry.Node.Right, entry.Level + 1);
                }

                return height;
            }
        }

        /// <inheritdoc />
        public void Insert(TKey key, TValue value)
        {
            RequireKey(key);
            var created = new TreeNode(key, value);
            if (root is null)
            {
                root = created;
            }
            else
            {
                AttachToParent(FindInsertionParent(key), created);
            }

            Count++;
        }

        /// <inheritdoc />
        public TValue Find(TKey key)
        {
            if (!TryFind(key, out TValue? value))
            {
                throw new ItemNotFoundException($"buscar la clave '{key}' en {StructureDescription}");
            }

            return value;
        }

        /// <inheritdoc />
        public bool TryFind(TKey key, [MaybeNullWhen(false)] out TValue value)
        {
            RequireKey(key);
            TreeNode? current = root;
            while (current is not null)
            {
                int comparison = comparer.Compare(key, current.Key);
                if (comparison == 0)
                {
                    value = current.Value;
                    return true;
                }

                // Por el invariante, basta bajar por un solo lado: se descarta el otro subárbol completo.
                current = comparison < 0 ? current.Left : current.Right;
            }

            value = default;
            return false;
        }

        /// <inheritdoc />
        public void Remove(TKey key)
        {
            RequireKey(key);
            (TreeNode? parent, TreeNode? node) = Locate(key);
            if (node is null)
            {
                throw new ItemNotFoundException($"eliminar la clave '{key}' de {StructureDescription}");
            }

            if (node.Left is not null && node.Right is not null)
            {
                RemoveWithTwoChildren(node);
            }
            else
            {
                RemoveWithAtMostOneChild(parent, node);
            }

            Count--;
        }

        /// <inheritdoc />
        public TValue[] ToInOrderArray()
        {
            // In-order iterativo: bajar a la izquierda apilando, visitar el tope y continuar por su derecha.
            var ordered = new TValue[Count];
            var pending = new LinkedStack<TreeNode>();
            int index = 0;
            TreeNode? current = root;
            while (current is not null || !pending.IsEmpty)
            {
                PushLeftSpine(pending, current);
                TreeNode visited = pending.Pop();
                ordered[index++] = visited.Value;
                current = visited.Right;
            }

            return ordered;
        }

        // Baja desde la raíz hasta el nodo que recibirá al nuevo como hijo. Si encuentra la clave, es duplicada.
        private TreeNode FindInsertionParent(TKey key)
        {
            TreeNode current = root!;
            while (true)
            {
                int comparison = comparer.Compare(key, current.Key);
                if (comparison == 0)
                {
                    throw new DuplicateKeyException(key!.ToString() ?? string.Empty, StructureDescription);
                }

                TreeNode? next = comparison < 0 ? current.Left : current.Right;
                if (next is null)
                {
                    return current;
                }

                current = next;
            }
        }

        private void AttachToParent(TreeNode parent, TreeNode child)
        {
            if (comparer.Compare(child.Key, parent.Key) < 0)
            {
                parent.Left = child;
            }
            else
            {
                parent.Right = child;
            }
        }

        // Devuelve el nodo con la clave y su padre (el padre es nulo si el nodo es la raíz).
        private (TreeNode? Parent, TreeNode? Node) Locate(TKey key)
        {
            TreeNode? parent = null;
            TreeNode? current = root;
            while (current is not null)
            {
                int comparison = comparer.Compare(key, current.Key);
                if (comparison == 0)
                {
                    break;
                }

                parent = current;
                current = comparison < 0 ? current.Left : current.Right;
            }

            return (parent, current);
        }

        // Casos 1 y 2: hoja (el hijo que sube es nulo) o un solo hijo (ese hijo ocupa el lugar del nodo).
        private void RemoveWithAtMostOneChild(TreeNode? parent, TreeNode node)
        {
            TreeNode? child = node.Left ?? node.Right;
            if (parent is null)
            {
                root = child;
            }
            else if (parent.Left == node)
            {
                parent.Left = child;
            }
            else
            {
                parent.Right = child;
            }

            node.Release();
        }

        // Caso 3: dos hijos. El sucesor in-order (mínimo del subárbol derecho) es la clave más pequeña mayor que
        // la del nodo, así que puede ocupar su lugar sin romper el invariante. Se copia su par al nodo y se
        // elimina el sucesor, que no tiene hijo izquierdo (si lo tuviera, no sería el mínimo): cae en el caso 1 o 2.
        private void RemoveWithTwoChildren(TreeNode node)
        {
            TreeNode successorParent = node;
            TreeNode successor = node.Right!;
            while (successor.Left is not null)
            {
                successorParent = successor;
                successor = successor.Left;
            }

            node.Key = successor.Key;
            node.Value = successor.Value;
            RemoveWithAtMostOneChild(successorParent, successor);
        }

        private static void PushLeftSpine(LinkedStack<TreeNode> pending, TreeNode? node)
        {
            for (TreeNode? current = node; current is not null; current = current.Left)
            {
                pending.Push(current);
            }
        }

        private static void PushIfPresent(LinkedStack<NodeAtLevel> pending, TreeNode? node, int level)
        {
            if (node is not null)
            {
                pending.Push(new NodeAtLevel(node, level));
            }
        }

        private static void RequireKey(TKey key)
        {
            if (key is null)
            {
                throw new ArgumentNullException(nameof(key), "El árbol binario de búsqueda no admite claves nulas.");
            }
        }

        private readonly record struct NodeAtLevel(TreeNode Node, int Level);

        private sealed class TreeNode
        {
            public TreeNode(TKey key, TValue value)
            {
                Key = key;
                Value = value;
            }

            public TKey Key { get; set; }

            public TValue Value { get; set; }

            public TreeNode? Left { get; set; }

            public TreeNode? Right { get; set; }

            public void Release()
            {
                Key = default!;
                Value = default!;
                Left = null;
                Right = null;
            }
        }
    }
}
