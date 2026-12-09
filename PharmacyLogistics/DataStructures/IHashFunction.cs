namespace PharmacyLogistics.DataStructures
{
    /// <summary>
    /// Función hash propia que la tabla hash recibe por inyección de dependencias. Permite cambiar
    /// la función sin modificar la tabla y no depende de la función hash integrada de .NET.
    /// </summary>
    /// <typeparam name="TKey">Tipo de la clave.</typeparam>
    public interface IHashFunction<TKey>
    {
        /// <summary>
        /// Calcula un valor hash no negativo y determinista para la clave (la misma clave produce
        /// siempre el mismo valor). Tiempo O(k), espacio O(1), k = longitud de la clave.
        /// </summary>
        /// <exception cref="ArgumentNullException">Si la clave es nula.</exception>
        int ComputeHash(TKey key);
    }
}
