using System.Diagnostics.CodeAnalysis;

namespace PharmacyLogistics.DataStructures
{
    /// <summary>
    /// TDA Tabla hash de claves únicas. Implementación prevista: encadenamiento separado con redimensionado
    /// dinámico y <see cref="IHashFunction{TKey}"/> propia (Fase 4).
    /// </summary>
    /// <typeparam name="TKey">Tipo de la clave; no se admiten nulas.</typeparam>
    /// <typeparam name="TValue">Tipo del valor asociado.</typeparam>
    public interface IHashTable<TKey, TValue>
    {
        /// <summary>Número de pares almacenados. Tiempo O(1), espacio O(1).</summary>
        int Count { get; }

        /// <summary>Número de cubetas del arreglo interno. Tiempo O(1), espacio O(1).</summary>
        int Capacity { get; }

        /// <summary>Veces que la tabla ha redimensionado su arreglo de cubetas. Tiempo O(1), espacio O(1).</summary>
        int ResizeCount { get; }

        /// <summary>Inserta un par. Tiempo O(1) promedio (O(n) si redimensiona), espacio O(1) amortizado.</summary>
        /// <exception cref="DuplicateKeyException">Si la clave ya existe.</exception>
        void Add(TKey key, TValue value);

        /// <summary>Devuelve el valor de la clave. Tiempo O(1) promedio, O(n) peor caso; espacio O(1).</summary>
        /// <exception cref="ItemNotFoundException">Si la clave no existe.</exception>
        TValue Get(TKey key);

        /// <summary>Busca el valor de la clave. Tiempo O(1) promedio, O(n) peor caso; espacio O(1).</summary>
        bool TryGet(TKey key, [MaybeNullWhen(false)] out TValue value);

        /// <summary>Indica si la clave existe. Tiempo O(1) promedio, espacio O(1).</summary>
        bool ContainsKey(TKey key);

        /// <summary>Elimina el par de la clave. Tiempo O(1) promedio, espacio O(1).</summary>
        /// <exception cref="ItemNotFoundException">Si la clave no existe.</exception>
        void Remove(TKey key);
    }
}
