namespace PharmacyLogistics.Domain
{
    /// <summary>
    /// Base de los criterios para ordenar paquetes de menor a mayor. Valida que no haya nulos, aplica el criterio de
    /// la clase derivada y, si empatan, desempata por número de guía (orden ordinal). Como el número de guía es único,
    /// dos paquetes distintos nunca empatan y el resultado del ordenamiento es determinista aunque QuickSort no sea
    /// estable. Para agregar un criterio nuevo basta con heredar de esta clase (abierta a extensión).
    /// </summary>
    public abstract class PackageComparer : IComparer<Package>
    {
        /// <summary>Compara dos paquetes. Tiempo O(1) más la comparación de los textos; espacio O(1).</summary>
        /// <exception cref="ArgumentNullException">Si alguno de los paquetes es nulo.</exception>
        public int Compare(Package? first, Package? second)
        {
            if (first is null || second is null)
            {
                throw new ArgumentNullException(
                    first is null ? nameof(first) : nameof(second), "No se puede comparar un paquete nulo.");
            }

            int byCriterion = CompareByCriterion(first, second);
            return byCriterion != 0
                ? byCriterion
                : string.CompareOrdinal(first.TrackingNumber, second.TrackingNumber);
        }

        /// <summary>Criterio principal: negativo si <paramref name="first"/> debe ir antes.</summary>
        protected abstract int CompareByCriterion(Package first, Package second);
    }
}
