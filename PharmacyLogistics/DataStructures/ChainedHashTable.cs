using System.Diagnostics.CodeAnalysis;

namespace PharmacyLogistics.DataStructures
{
    /// <summary>
    /// Tabla hash con encadenamiento separado: un arreglo de cubetas donde cada cubeta es una lista enlazada de
    /// entradas cuyas claves cayeron en el mismo índice (colisiones). La función hash se recibe por inyección.
    /// Espacio O(n + m), n = entradas, m = cubetas.
    /// </summary>
    /// <remarks>
    /// Invariantes: cada entrada está en la cubeta <c>hash(clave) % Capacity</c>; no hay claves repetidas; el
    /// factor de carga n / m nunca supera 0.75 (si lo haría, la tabla crece antes de insertar). Con carga acotada,
    /// las listas son cortas en promedio y las operaciones cuestan O(1) promedio.
    /// </remarks>
    /// <typeparam name="TKey">Tipo de la clave; no se admiten nulas.</typeparam>
    /// <typeparam name="TValue">Tipo del valor.</typeparam>
    public sealed class ChainedHashTable<TKey, TValue> : IHashTable<TKey, TValue>
    {
        private const int DefaultCapacity = 16;
        private const double MaxLoadFactor = 0.75;
        private const string StructureDescription = "la tabla hash";

        private readonly IHashFunction<TKey> hashFunction;
        private readonly IEqualityComparer<TKey> keyComparer;
        private HashEntry?[] buckets;

        /// <summary>Crea una tabla vacía con 16 cubetas. Tiempo O(1), espacio O(1).</summary>
        /// <exception cref="ArgumentNullException">Si la función hash es nula.</exception>
        public ChainedHashTable(IHashFunction<TKey> hashFunction)
            : this(hashFunction, DefaultCapacity)
        {
        }

        /// <summary>Crea una tabla vacía con la capacidad indicada. Tiempo O(m), espacio O(m).</summary>
        /// <exception cref="ArgumentNullException">Si la función hash es nula.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Si la capacidad no es mayor que cero.</exception>
        public ChainedHashTable(IHashFunction<TKey> hashFunction, int initialCapacity)
            : this(hashFunction, initialCapacity, EqualityComparer<TKey>.Default)
        {
        }

        /// <summary>
        /// Crea una tabla vacía que decide la igualdad de claves con el comparador indicado (por ejemplo, uno que
        /// cuenta comparaciones para un benchmark). Tiempo O(m), espacio O(m).
        /// </summary>
        /// <exception cref="ArgumentNullException">Si la función hash o el comparador son nulos.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Si la capacidad no es mayor que cero.</exception>
        public ChainedHashTable(
            IHashFunction<TKey> hashFunction, int initialCapacity, IEqualityComparer<TKey> keyComparer)
        {
            this.hashFunction = hashFunction ?? throw new ArgumentNullException(
                nameof(hashFunction), "La tabla hash necesita una función hash.");
            this.keyComparer = keyComparer ?? throw new ArgumentNullException(
                nameof(keyComparer), "La tabla hash necesita un comparador de igualdad de claves.");
            if (initialCapacity <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(initialCapacity), initialCapacity,
                    "La capacidad inicial de la tabla debe ser mayor que cero.");
            }

            buckets = new HashEntry?[initialCapacity];
        }

        /// <inheritdoc />
        public int Count { get; private set; }

        /// <inheritdoc />
        public int Capacity => buckets.Length;

        /// <inheritdoc />
        public int ResizeCount { get; private set; }

        /// <summary>Factor de carga actual (entradas / cubetas). Tiempo O(1), espacio O(1).</summary>
        public double LoadFactor => (double)Count / buckets.Length;

        /// <summary>
        /// Longitud de la cadena más larga (peor caso de búsqueda actual). Tiempo O(n + m), espacio O(1).
        /// </summary>
        public int LongestChainLength
        {
            get
            {
                int longest = 0;
                foreach (HashEntry? head in buckets)
                {
                    longest = Math.Max(longest, CountChain(head));
                }

                return longest;
            }
        }

        /// <inheritdoc />
        public void Add(TKey key, TValue value)
        {
            RequireKey(key);
            if (FindEntry(key) is not null)
            {
                throw new DuplicateKeyException(key!.ToString() ?? string.Empty, StructureDescription);
            }

            if (Count + 1 > MaxLoadFactor * buckets.Length)
            {
                Resize();
            }

            // Se inserta al inicio de la cadena: O(1), no hace falta recorrerla.
            int index = IndexFor(key, buckets.Length);
            buckets[index] = new HashEntry(key, value, buckets[index]);
            Count++;
        }

        /// <inheritdoc />
        public TValue Get(TKey key)
        {
            if (!TryGet(key, out TValue? value))
            {
                throw new ItemNotFoundException($"obtener el valor de la clave '{key}' en {StructureDescription}");
            }

            return value;
        }

        /// <inheritdoc />
        public bool TryGet(TKey key, [MaybeNullWhen(false)] out TValue value)
        {
            RequireKey(key);
            HashEntry? entry = FindEntry(key);
            value = entry is null ? default : entry.Value;
            return entry is not null;
        }

        /// <inheritdoc />
        public bool ContainsKey(TKey key)
        {
            RequireKey(key);
            return FindEntry(key) is not null;
        }

        /// <inheritdoc />
        public void Remove(TKey key)
        {
            RequireKey(key);
            int index = IndexFor(key, buckets.Length);
            HashEntry? previous = null;
            HashEntry? current = buckets[index];
            while (current is not null && !AreEqual(current.Key, key))
            {
                previous = current;
                current = current.Next;
            }

            if (current is null)
            {
                throw new ItemNotFoundException($"eliminar la clave '{key}' de {StructureDescription}");
            }

            Unlink(index, previous, current);
        }

        // Puentea la entrada (el anterior apunta al siguiente) y libera sus referencias.
        private void Unlink(int index, HashEntry? previous, HashEntry removed)
        {
            if (previous is null)
            {
                buckets[index] = removed.Next;
            }
            else
            {
                previous.Next = removed.Next;
            }

            removed.Release();
            Count--;
        }

        private HashEntry? FindEntry(TKey key)
        {
            HashEntry? current = buckets[IndexFor(key, buckets.Length)];
            while (current is not null && !AreEqual(current.Key, key))
            {
                current = current.Next;
            }

            return current;
        }

        // Redimensionado: arreglo de 2m + 1 cubetas (impar, reparte mejor) y se recalcula la cubeta de cada
        // entrada, porque el índice depende de la capacidad. Se reutilizan los mismos nodos: O(n + m).
        private void Resize()
        {
            var larger = new HashEntry?[buckets.Length * 2 + 1];
            foreach (HashEntry? head in buckets)
            {
                MoveChain(head, larger);
            }

            buckets = larger;
            ResizeCount++;
        }

        private void MoveChain(HashEntry? entry, HashEntry?[] target)
        {
            while (entry is not null)
            {
                HashEntry? next = entry.Next;
                int index = IndexFor(entry.Key, target.Length);
                entry.Next = target[index];
                target[index] = entry;
                entry = next;
            }
        }

        private int IndexFor(TKey key, int capacity) => hashFunction.ComputeHash(key) % capacity;

        private bool AreEqual(TKey first, TKey second) => keyComparer.Equals(first, second);

        private static int CountChain(HashEntry? head)
        {
            int length = 0;
            for (HashEntry? current = head; current is not null; current = current.Next)
            {
                length++;
            }

            return length;
        }

        private static void RequireKey(TKey key)
        {
            if (key is null)
            {
                throw new ArgumentNullException(nameof(key), "La tabla hash no admite claves nulas.");
            }
        }

        private sealed class HashEntry
        {
            public HashEntry(TKey key, TValue value, HashEntry? next)
            {
                Key = key;
                Value = value;
                Next = next;
            }

            public TKey Key { get; private set; }

            public TValue Value { get; private set; }

            public HashEntry? Next { get; set; }

            public void Release()
            {
                Key = default!;
                Value = default!;
                Next = null;
            }
        }
    }
}
