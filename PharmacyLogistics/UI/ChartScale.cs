namespace PharmacyLogistics.UI
{
    /// <summary>
    /// Escala del eje vertical. La logarítmica permite ver en la misma gráfica valores muy distintos, como la
    /// búsqueda en tabla hash (≈ 1 comparación) y la secuencial (≈ 75,000 comparaciones).
    /// </summary>
    public enum ChartScale
    {
        Linear,
        Logarithmic
    }
}
