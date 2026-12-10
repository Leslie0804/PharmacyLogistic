namespace PharmacyLogistics.Domain
{
    /// <summary>Ordena paquetes por peso, del más ligero al más pesado; empate por número de guía.</summary>
    public sealed class PackageWeightComparer : PackageComparer
    {
        protected override int CompareByCriterion(Package first, Package second)
        {
            return first.WeightKg.CompareTo(second.WeightKg);
        }
    }
}
