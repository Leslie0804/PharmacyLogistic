namespace PharmacyLogistics.Algorithms
{
    /// <summary>
    /// Contrato de un algoritmo de ordenamiento en sitio y sin estado: cada llamada devuelve las operaciones
    /// que realizó. Implementación: <see cref="QuickSorter{T}"/> (mediana de tres y partición de Hoare).
    /// </summary>
    /// <typeparam name="T">Tipo de los elementos a ordenar.</typeparam>
    public interface ISorter<T>
    {
        /// <summary>
        /// Ordena el arreglo de menor a mayor según el comparador y devuelve las comparaciones e intercambios.
        /// QuickSort: tiempo O(n log n) promedio, O(n²) peor caso; espacio O(log n) por la recursión
        /// sobre la partición menor.
        /// </summary>
        /// <exception cref="ArgumentNullException">Si el arreglo o el comparador son nulos.</exception>
        SortStatistics Sort(T[] items, IComparer<T> comparer);
    }
}
