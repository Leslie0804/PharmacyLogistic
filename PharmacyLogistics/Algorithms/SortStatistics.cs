namespace PharmacyLogistics.Algorithms
{
    /// <summary>Operaciones que realizó un ordenamiento: se usan en los benchmarks.</summary>
    public readonly struct SortStatistics
    {
        /// <summary>Guarda los conteos de una ejecución del ordenamiento. Tiempo O(1), espacio O(1).</summary>
        public SortStatistics(long comparisons, long swaps)
        {
            Comparisons = comparisons;
            Swaps = swaps;
        }

        /// <summary>Comparaciones entre elementos.</summary>
        public long Comparisons { get; }

        /// <summary>Intercambios de posición entre elementos.</summary>
        public long Swaps { get; }
    }
}
