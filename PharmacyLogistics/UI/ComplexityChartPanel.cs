using System.Drawing.Drawing2D;

namespace PharmacyLogistics.UI
{
    /// <summary>
    /// Gráfica de líneas dibujada con GDI+ para comparar curvas teóricas contra valores medidos. Las series medidas
    /// se dibujan con línea continua y puntos; las teóricas, con línea punteada. Doble búfer: no parpadea al
    /// redibujarse ni al cambiar de tamaño. Solo dibuja lo que recibe en <see cref="ShowChart"/>: no calcula nada.
    /// </summary>
    public sealed class ComplexityChartPanel : Panel
    {
        private const string EmptyMessage = "Ejecuta un benchmark para ver la gráfica.";
        private const int LeftMargin = 70;
        private const int RightMargin = 18;
        private const int TopMargin = 44;
        private const int AxisTitleHeight = 34;
        private const int MinimumPlotSize = 40;
        private const int MarkerRadius = 4;
        private const int LegendColumns = 2;
        private const int LegendRowHeight = 16;
        private const int LegendSampleWidth = 24;

        private readonly Font titleFont = new("Segoe UI", 9F, FontStyle.Bold);
        private readonly Font labelFont = new("Segoe UI", 8F);
        private ChartDefinition? chart;

        /// <summary>Crea el panel con doble búfer (sin parpadeo) y redibujado al cambiar de tamaño.</summary>
        public ComplexityChartPanel()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Color.White;
        }

        /// <summary>Muestra la gráfica indicada y redibuja. Tiempo O(1); el dibujo es O(puntos).</summary>
        /// <exception cref="ArgumentNullException">Si la definición es nula.</exception>
        public void ShowChart(ChartDefinition definition)
        {
            chart = definition ?? throw new ArgumentNullException(
                nameof(definition), "La gráfica necesita su definición.");
            Invalidate();
        }

        /// <summary>Quita la gráfica y muestra el mensaje inicial.</summary>
        public void ClearChart()
        {
            chart = null;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics graphics = e.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            if (chart is null || !ChartAxes.HasPoints(chart) || !TryGetPlotArea(chart, out Rectangle plot))
            {
                DrawCenteredMessage(graphics);
                return;
            }

            var axes = ChartAxes.Create(chart, plot);
            DrawTitles(graphics, chart, plot);
            DrawXGrid(graphics, axes);
            DrawYGrid(graphics, axes);
            DrawAllSeries(graphics, chart, axes);
            DrawLegend(graphics, chart, plot);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                titleFont.Dispose();
                labelFont.Dispose();
            }

            base.Dispose(disposing);
        }

        // El área de la gráfica deja espacio arriba para el título, a la izquierda para los valores del eje y abajo
        // para el título del eje X y la leyenda (que crece con el número de series).
        private bool TryGetPlotArea(ChartDefinition definition, out Rectangle plot)
        {
            int legendRows = (definition.SeriesCount + LegendColumns - 1) / LegendColumns;
            int bottomMargin = AxisTitleHeight + (legendRows * LegendRowHeight) + 6;
            plot = new Rectangle(LeftMargin, TopMargin,
                ClientSize.Width - LeftMargin - RightMargin, ClientSize.Height - TopMargin - bottomMargin);
            return plot.Width >= MinimumPlotSize && plot.Height >= MinimumPlotSize;
        }

        private void DrawCenteredMessage(Graphics graphics)
        {
            using var format = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };
            graphics.DrawString(EmptyMessage, labelFont, Brushes.Gray, ClientRectangle, format);
        }

        private void DrawTitles(Graphics graphics, ChartDefinition definition, Rectangle plot)
        {
            using var centered = new StringFormat { Alignment = StringAlignment.Center };
            var titleArea = new RectangleF(0, 6, ClientSize.Width, 18);
            graphics.DrawString(definition.Title, titleFont, Brushes.Black, titleArea, centered);
            graphics.DrawString(definition.YAxisTitle, labelFont, Brushes.DimGray, 6, TopMargin - 18);
            var xTitleArea = new RectangleF(plot.Left, plot.Bottom + 16, plot.Width, 16);
            graphics.DrawString(definition.XAxisTitle, labelFont, Brushes.DimGray, xTitleArea, centered);
        }

        private void DrawXGrid(Graphics graphics, ChartAxes axes)
        {
            using var gridPen = new Pen(Color.Gainsboro);
            using var centered = new StringFormat { Alignment = StringAlignment.Center };
            foreach (double tick in axes.XTicks())
            {
                float x = axes.ToScreenX(tick);
                graphics.DrawLine(gridPen, x, axes.Plot.Top, x, axes.Plot.Bottom);
                graphics.DrawString(FormatTick(tick), labelFont, Brushes.Black, x, axes.Plot.Bottom + 2, centered);
            }
        }

        private void DrawYGrid(Graphics graphics, ChartAxes axes)
        {
            using var gridPen = new Pen(Color.Gainsboro);
            using var axisPen = new Pen(Color.Black);
            using var rightAligned = new StringFormat
            {
                Alignment = StringAlignment.Far,
                LineAlignment = StringAlignment.Center
            };
            foreach (double tick in axes.YTicks())
            {
                float y = axes.ToScreenY(tick);
                graphics.DrawLine(gridPen, axes.Plot.Left, y, axes.Plot.Right, y);
                graphics.DrawString(FormatTick(tick), labelFont, Brushes.Black, axes.Plot.Left - 4, y, rightAligned);
            }

            graphics.DrawRectangle(axisPen, axes.Plot);
        }

        // Se recorta al área de la gráfica (más el radio de los puntos) para que ninguna curva se salga de ella.
        private static void DrawAllSeries(Graphics graphics, ChartDefinition definition, ChartAxes axes)
        {
            Rectangle clip = axes.Plot;
            clip.Inflate(MarkerRadius, MarkerRadius);
            graphics.SetClip(clip);
            for (int index = 0; index < definition.SeriesCount; index++)
            {
                DrawSeries(graphics, definition.SeriesAt(index), axes);
            }

            graphics.ResetClip();
        }

        private static void DrawSeries(Graphics graphics, ChartSeries series, ChartAxes axes)
        {
            PointF[] points = axes.ToScreen(series);
            using Pen pen = CreatePen(series);
            if (points.Length > 1)
            {
                graphics.DrawLines(pen, points);
            }

            if (series.Kind == ChartSeriesKind.Measured)
            {
                DrawMarkers(graphics, series.Color, points);
            }
        }

        private static Pen CreatePen(ChartSeries series)
        {
            bool isMeasured = series.Kind == ChartSeriesKind.Measured;
            return new Pen(series.Color, isMeasured ? 2F : 1.6F)
            {
                DashStyle = isMeasured ? DashStyle.Solid : DashStyle.Dash
            };
        }

        private static void DrawMarkers(Graphics graphics, Color color, PointF[] points)
        {
            using var brush = new SolidBrush(color);
            foreach (PointF point in points)
            {
                graphics.FillEllipse(brush, point.X - MarkerRadius, point.Y - MarkerRadius,
                    2 * MarkerRadius, 2 * MarkerRadius);
            }
        }

        // Leyenda en dos columnas, debajo del título del eje X: nunca tapa las curvas.
        private void DrawLegend(Graphics graphics, ChartDefinition definition, Rectangle plot)
        {
            float columnWidth = (float)plot.Width / LegendColumns;
            float top = plot.Bottom + AxisTitleHeight;
            for (int index = 0; index < definition.SeriesCount; index++)
            {
                float x = plot.Left + (index % LegendColumns * columnWidth);
                float y = top + (index / LegendColumns * LegendRowHeight);
                DrawLegendEntry(graphics, definition.SeriesAt(index), new PointF(x, y));
            }
        }

        private void DrawLegendEntry(Graphics graphics, ChartSeries series, PointF origin)
        {
            float middle = origin.Y + (LegendRowHeight / 2F);
            using Pen pen = CreatePen(series);
            graphics.DrawLine(pen, origin.X, middle, origin.X + LegendSampleWidth, middle);
            if (series.Kind == ChartSeriesKind.Measured)
            {
                DrawMarkers(graphics, series.Color, [new PointF(origin.X + (LegendSampleWidth / 2F), middle)]);
            }

            graphics.DrawString(series.Name, labelFont, Brushes.Black, origin.X + LegendSampleWidth + 4, origin.Y);
        }

        // Valores compactos: 2,000,000 → "2 M", 50,000 → "50 k", 0.001 → "0.001".
        private static string FormatTick(double value)
        {
            double magnitude = Math.Abs(value);
            if (magnitude >= 1_000_000)
            {
                return $"{value / 1_000_000:0.##} M";
            }

            if (magnitude >= 1_000)
            {
                return $"{value / 1_000:0.##} k";
            }

            return magnitude >= 1 || magnitude == 0 ? value.ToString("0.##") : value.ToString("0.#####");
        }

        /// <summary>
        /// Traduce valores (n, y) a pixeles. El eje X va de 0 a un valor "redondo" mayor que el n más grande; el Y,
        /// de 0 a un valor redondo (escala lineal) o entre potencias de 10 (escala logarítmica).
        /// </summary>
        private sealed class ChartAxes
        {
            private const int TickCount = 5;

            private readonly double xMax;
            private readonly double yMin;
            private readonly double yMax;
            private readonly ChartScale scale;

            private ChartAxes(Rectangle plot, ValueExtent extent, ChartScale scale)
            {
                Plot = plot;
                this.scale = scale;
                xMax = NiceCeiling(extent.MaximumX);
                bool isLogarithmic = scale == ChartScale.Logarithmic;
                yMin = isLogarithmic ? DecadeFloor(extent.MinimumPositiveY) : 0;
                yMax = isLogarithmic
                    ? DecadeCeiling(extent.MinimumPositiveY, extent.MaximumY)
                    : NiceCeiling(extent.MaximumY);
            }

            public Rectangle Plot { get; }

            public static bool HasPoints(ChartDefinition definition)
            {
                for (int index = 0; index < definition.SeriesCount; index++)
                {
                    if (definition.SeriesAt(index).PointCount > 0)
                    {
                        return true;
                    }
                }

                return false;
            }

            public static ChartAxes Create(ChartDefinition definition, Rectangle plot)
            {
                return new ChartAxes(plot, ValueExtent.Of(definition), definition.YScale);
            }

            public float ToScreenX(double x) => Plot.Left + (float)(x / xMax * Plot.Width);

            public float ToScreenY(double y) => Plot.Bottom - (float)(FractionOfHeight(y) * Plot.Height);

            public PointF[] ToScreen(ChartSeries series)
            {
                var points = new PointF[series.PointCount];
                for (int i = 0; i < points.Length; i++)
                {
                    points[i] = new PointF(ToScreenX(series.XAt(i)), ToScreenY(series.YAt(i)));
                }

                return points;
            }

            public double[] XTicks() => LinearTicks(xMax);

            public double[] YTicks() => scale == ChartScale.Logarithmic ? DecadeTicks(yMin, yMax) : LinearTicks(yMax);

            // En escala logarítmica, cada potencia de 10 ocupa la misma altura; un valor ≤ 0 se dibuja en el piso.
            private double FractionOfHeight(double y)
            {
                if (scale == ChartScale.Linear)
                {
                    return (y - yMin) / (yMax - yMin);
                }

                double bottom = Math.Log10(yMin);
                return (Math.Log10(Math.Max(y, yMin)) - bottom) / (Math.Log10(yMax) - bottom);
            }

            // Paso "redondo" (1, 2 o 5 por una potencia de 10) que da unas 5 divisiones.
            private static double NiceStep(double maximum)
            {
                double raw = maximum / TickCount;
                double power = Math.Pow(10, Math.Floor(Math.Log10(raw)));
                double normalized = raw / power;
                double factor = normalized <= 1 ? 1 : normalized <= 2 ? 2 : normalized <= 5 ? 5 : 10;
                return factor * power;
            }

            private static double NiceCeiling(double maximum)
            {
                if (!(maximum > 0))
                {
                    return 1;
                }

                double step = NiceStep(maximum);
                return Math.Ceiling((maximum / step) - 1e-9) * step;
            }

            private static double[] LinearTicks(double maximum)
            {
                double step = NiceStep(maximum);
                var ticks = new double[(int)Math.Floor((maximum / step) + 1e-9) + 1];
                for (int i = 0; i < ticks.Length; i++)
                {
                    ticks[i] = i * step;
                }

                return ticks;
            }

            private static double DecadeFloor(double value) => Math.Pow(10, Math.Floor(Math.Log10(value)));

            private static double DecadeCeiling(double minimum, double maximum)
            {
                double ceiling = Math.Pow(10, Math.Ceiling(Math.Log10(maximum)));
                return ceiling > DecadeFloor(minimum) ? ceiling : DecadeFloor(minimum) * 10;
            }

            private static double[] DecadeTicks(double minimum, double maximum)
            {
                int first = (int)Math.Round(Math.Log10(minimum));
                var ticks = new double[(int)Math.Round(Math.Log10(maximum)) - first + 1];
                for (int i = 0; i < ticks.Length; i++)
                {
                    ticks[i] = Math.Pow(10, first + i);
                }

                return ticks;
            }
        }

        /// <summary>Valores extremos de todas las series: definen hasta dónde llegan los ejes.</summary>
        private readonly record struct ValueExtent(double MaximumX, double MaximumY, double MinimumPositiveY)
        {
            public static ValueExtent Of(ChartDefinition definition)
            {
                var extent = new ValueExtent(0, 0, double.PositiveInfinity);
                for (int index = 0; index < definition.SeriesCount; index++)
                {
                    extent = extent.Include(definition.SeriesAt(index));
                }

                // Sin valores positivos (por ejemplo, todo en cero) la escala logarítmica empieza en 1.
                return double.IsPositiveInfinity(extent.MinimumPositiveY)
                    ? extent with { MinimumPositiveY = 1 }
                    : extent;
            }

            private ValueExtent Include(ChartSeries series)
            {
                ValueExtent extent = this;
                for (int i = 0; i < series.PointCount; i++)
                {
                    double y = series.YAt(i);
                    double minimumPositive = y > 0 ? Math.Min(extent.MinimumPositiveY, y) : extent.MinimumPositiveY;
                    extent = new ValueExtent(Math.Max(extent.MaximumX, series.XAt(i)), Math.Max(extent.MaximumY, y),
                        minimumPositive);
                }

                return extent;
            }
        }
    }
}
