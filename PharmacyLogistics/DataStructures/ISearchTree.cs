using System.Diagnostics.CodeAnalysis;

namespace PharmacyLogistics.DataStructures
{
    /// <summary>
    /// TDA Árbol de búsqueda con claves únicas y ordenadas. Implementación prevista: árbol binario de
    /// búsqueda (Fase 4). Complejidad O(h), donde h es la altura: O(log n) promedio y O(n) si el árbol
    /// se degenera en una lista.
    /// </summary>
    /// <typeparam name="TKey">Tipo de la clave; se compara con <see cref="IComparer{T}"/>.</typeparam>
    /// <typeparam name="TValue">Tipo del valor asociado.</typeparam>
    public interface ISearchTree<TKey, TValue>
    {
        /// <summary>Número de nodos. Tiempo O(1), espacio O(1).</summary>
        int Count { get; }

        /// <summary>
        /// Altura del árbol medida en niveles (vacío = 0, solo raíz = 1). Tiempo O(n), espacio O(h).
        /// </summary>
        int Height { get; }

        /// <summary>Inserta un par. Tiempo O(h), espacio O(1) (iterativo).</summary>
        /// <exception cref="DuplicateKeyException">Si la clave ya existe.</exception>
        void Insert(TKey key, TValue value);

        /// <summary>Devuelve el valor de la clave. Tiempo O(h), espacio O(1).</summary>
        /// <exception cref="ItemNotFoundException">Si la clave no existe.</exception>
        TValue Find(TKey key);

        /// <summary>Busca el valor de la clave. Tiempo O(h), espacio O(1).</summary>
        bool TryFind(TKey key, [MaybeNullWhen(false)] out TValue value);

        /// <summary>
        /// Elimina la clave cubriendo los tres casos: hoja, un hijo y dos hijos (con el sucesor in-order).
        /// Tiempo O(h), espacio O(1).
        /// </summary>
        /// <exception cref="ItemNotFoundException">Si la clave no existe.</exception>
        void Remove(TKey key);

        /// <summary>Valores ordenados por clave (recorrido in-order). Tiempo O(n), espacio O(n).</summary>
        TValue[] ToInOrderArray();
    }
}
