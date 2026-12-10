using PharmacyLogistics.Algorithms;
using PharmacyLogistics.Domain;

namespace PharmacyLogistics.Services
{
    /// <summary>Paquetes ya ordenados con un criterio, y las operaciones que costó ordenarlos.</summary>
    public sealed class PackageSortResult
    {
        private readonly Package[] packages;

        /// <summary>Guarda los paquetes ya ordenados, el criterio y los conteos. Tiempo O(1), espacio O(1).</summary>
        /// <exception cref="ArgumentNullException">Si los paquetes son nulos.</exception>
        public PackageSortResult(PackageSortCriterion criterion, Package[] packages, SortStatistics statistics)
        {
            this.packages = packages ?? throw new ArgumentNullException(
                nameof(packages), "El resultado del ordenamiento necesita los paquetes.");
            Criterion = criterion;
            Statistics = statistics;
        }

        public PackageSortCriterion Criterion { get; }

        public SortStatistics Statistics { get; }

        public int Count => packages.Length;

        /// <summary>Copia de los paquetes en el orden resultante. Tiempo O(n), espacio O(n).</summary>
        public Package[] GetPackages() => (Package[])packages.Clone();
    }
}
