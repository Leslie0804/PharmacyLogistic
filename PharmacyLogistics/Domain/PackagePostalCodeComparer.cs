namespace PharmacyLogistics.Domain
{
    /// <summary>
    /// Ordena paquetes por código postal del destino (orden ordinal: los códigos tienen 5 dígitos, así que coincide
    /// con el orden numérico); empate por número de guía. Agrupa los paquetes de la misma zona para el reparto.
    /// </summary>
    public sealed class PackagePostalCodeComparer : PackageComparer
    {
        protected override int CompareByCriterion(Package first, Package second)
        {
            return string.CompareOrdinal(first.PostalCode, second.PostalCode);
        }
    }
}
