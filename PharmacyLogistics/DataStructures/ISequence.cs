using System.Diagnostics.CodeAnalysis;

namespace PharmacyLogistics.DataStructures
{
    /// <summary>
    /// TDA Secuencia: colección lineal que conserva el orden de inserción y crece según se necesite.
    /// No admite elementos nulos.
    /// </summary>
    /// <typeparam name="T">Tipo de los elementos almacenados.</typeparam>
    public interface ISequence<T>
    {
        /// <summary>Número de elementos almacenados. Tiempo O(1), espacio O(1).</summary>
        int Count { get; }

        /// <summary>Indica si la secuencia no tiene elementos. Tiempo O(1), espacio O(1).</summary>
        bool IsEmpty { get; }

        /// <summary>Agrega un elemento al final. Tiempo O(1), espacio O(1) adicional.</summary>
        /// <exception cref="ArgumentNullException">Si el elemento es nulo.</exception>
        void Add(T item);

        /// <summary>Elimina la primera aparición del elemento. Tiempo O(n), espacio O(1).</summary>
        /// <exception cref="ItemNotFoundException">Si el elemento no está en la secuencia.</exception>
        void Remove(T item);

        /// <summary>Intenta eliminar la primera aparición del elemento. Tiempo O(n), espacio O(1).</summary>
        /// <returns><c>true</c> si se eliminó; <c>false</c> si no estaba.</returns>
        bool TryRemove(T item);

        /// <summary>Indica si el elemento está en la secuencia. Tiempo O(n), espacio O(1).</summary>
        bool Contains(T item);

        /// <summary>Devuelve el primer elemento que cumple la condición. Tiempo O(n), espacio O(1).</summary>
        /// <exception cref="ItemNotFoundException">Si ningún elemento cumple la condición.</exception>
        T Find(Predicate<T> match);

        /// <summary>Busca el primer elemento que cumple la condición. Tiempo O(n), espacio O(1).</summary>
        /// <returns><c>true</c> si lo encontró; en ese caso <paramref name="item"/> contiene el elemento.</returns>
        bool TryFind(Predicate<T> match, [MaybeNullWhen(false)] out T item);

        /// <summary>Copia los elementos, en orden, a un arreglo nuevo. Tiempo O(n), espacio O(n).</summary>
        T[] ToArray();

        /// <summary>Elimina todos los elementos y libera sus referencias. Tiempo O(n), espacio O(1).</summary>
        void Clear();
    }
}
