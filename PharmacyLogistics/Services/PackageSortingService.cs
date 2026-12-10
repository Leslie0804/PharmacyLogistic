using PharmacyLogistics.Algorithms;
using PharmacyLogistics.Domain;

namespace PharmacyLogistics.Services
{
    /// <summary>
    /// Ordena los paquetes del escenario por peso, código postal o urgencia con el ordenamiento recibido
    /// (QuickSort en el programa). Cada llamada ordena una copia: el escenario no cambia.
    /// </summary>
    public sealed class PackageSortingService
    {
        private readonly SampleScenario scenario;
        private readonly ISorter<Package> sorter;

        /// <exception cref="ArgumentNullException">Si el escenario o el ordenamiento son nulos.</exception>
        public PackageSortingService(SampleScenario scenario, ISorter<Package> sorter)
        {
            this.scenario = scenario ?? throw new ArgumentNullException(
                nameof(scenario), "El ordenamiento de paquetes necesita el escenario.");
            this.sorter = sorter ?? throw new ArgumentNullException(
                nameof(sorter), "El ordenamiento de paquetes necesita un algoritmo de ordenamiento.");
        }

        /// <summary>
        /// Ordena una copia de los paquetes con el criterio indicado. Tiempo O(n log n) promedio; espacio O(n) de
        /// la copia más O(log n) del QuickSort.
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">Si el criterio no existe.</exception>
        public PackageSortResult Sort(PackageSortCriterion criterion)
        {
            PackageComparer comparer = CreateComparer(criterion);
            Package[] packages = scenario.Packages;
            SortStatistics statistics = sorter.Sort(packages, comparer);
            return new PackageSortResult(criterion, packages, statistics);
        }

        private static PackageComparer CreateComparer(PackageSortCriterion criterion)
        {
            return criterion switch
            {
                PackageSortCriterion.Weight => new PackageWeightComparer(),
                PackageSortCriterion.PostalCode => new PackagePostalCodeComparer(),
                PackageSortCriterion.Urgency => new PackageUrgencyComparer(),
                _ => throw new ArgumentOutOfRangeException(
                    nameof(criterion), criterion, "Criterio de ordenamiento de paquetes desconocido.")
            };
        }
    }
}
