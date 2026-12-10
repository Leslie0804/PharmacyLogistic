namespace PharmacyLogistics.UI
{
    /// <summary>Una serie de la gráfica: sus puntos (x, y), su nombre en la leyenda, su color y su estilo.</summary>
    public sealed class ChartSeries
    {
        private readonly double[] xValues = [];
        private readonly double[] yValues = [];

        public required string Name { get; init; }

        public required ChartSeriesKind Kind { get; init; }

        public required Color Color { get; init; }

        public required double[] XValues { get => (double[])xValues.Clone(); init => xValues = CopyOf(value); }

        public required double[] YValues { get => (double[])yValues.Clone(); init => yValues = CopyOf(value); }

        /// <summary>Puntos dibujables: si los arreglos difieren en tamaño, se usa el menor.</summary>
        public int PointCount => Math.Min(xValues.Length, yValues.Length);

        /// <summary>Coordenada x del punto indicado. Tiempo O(1).</summary>
        public double XAt(int index) => xValues[index];

        /// <summary>Coordenada y del punto indicado. Tiempo O(1).</summary>
        public double YAt(int index) => yValues[index];

        private static double[] CopyOf(double[] values) => (double[])(values ?? throw new ArgumentNullException(
            nameof(values), "Una serie de la gráfica necesita sus valores.")).Clone();
    }
}
