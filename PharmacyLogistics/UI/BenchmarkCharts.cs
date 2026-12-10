using PharmacyLogistics.Algorithms;
using PharmacyLogistics.DataStructures;
using PharmacyLogistics.Services;
using static PharmacyLogistics.UI.DisplayText;

namespace PharmacyLogistics.UI
{
    /// <summary>
    /// Convierte los resultados de los benchmarks en gráficas "teórico contra empírico". Cada serie medida va junto
    /// a su curva teórica: en las gráficas de tiempo, la constante c de c·f(n) se ajusta por mínimos cuadrados con
    /// TODOS los tamaños medidos; en las de comparaciones, la función teórica se dibuja tal cual, sin ajuste.
    /// </summary>
    public static class BenchmarkCharts
    {
        private const int CurveSamples = 40;
        private static readonly Color ReferenceColor = Color.DimGray;
        private static readonly Color[] SeriesColors = [Color.RoyalBlue, Color.SeaGreen, Color.DarkOrange];
        private static readonly SortDataKind[] SortKinds =
            [SortDataKind.Random, SortDataKind.Sorted, SortDataKind.Reversed];
        private static readonly SearchStructureKind[] SearchKinds =
            [SearchStructureKind.HashTable, SearchStructureKind.BinarySearchTree, SearchStructureKind.Sequential];

        private static readonly ChartLabels SortTimesLabels = new()
        {
            Title = "Tiempo medido (mediana) vs c·n·log₂ n ajustada por mínimos cuadrados",
            XAxisTitle = "n (elementos)",
            YAxisTitle = "Tiempo (ms)",
            YScale = ChartScale.Linear
        };

        private static readonly ChartLabels SortComparisonsLabels = new()
        {
            Title = "Comparaciones contadas vs n·log₂ n (sin ajuste)",
            XAxisTitle = "n (elementos)",
            YAxisTitle = "Comparaciones",
            YScale = ChartScale.Linear
        };

        private static readonly ChartLabels SearchTimesLabels = new()
        {
            Title = "Tiempo por búsqueda vs c·f(n) ajustada por mínimos cuadrados (escala logarítmica)",
            XAxisTitle = "n (claves cargadas)",
            YAxisTitle = "Microsegundos por búsqueda",
            YScale = ChartScale.Logarithmic
        };

        private static readonly ChartLabels SearchComparisonsLabels = new()
        {
            Title = "Comparaciones por búsqueda vs f(n) teórica, sin ajuste (escala logarítmica)",
            XAxisTitle = "n (claves cargadas)",
            YAxisTitle = "Comparaciones por búsqueda",
            YScale = ChartScale.Logarithmic
        };

        /// <summary>Función n·log₂ n (vale 0 para n ≤ 1). Tiempo O(1).</summary>
        public static double NLogN(double size) => size <= 1 ? 0 : size * Math.Log2(size);

        /// <summary>Mediana del tiempo medido y curva c·n·log₂ n ajustada, por tipo de datos. Tiempo O(k).</summary>
        /// <exception cref="ArgumentNullException">Si los resultados son nulos.</exception>
        public static ChartDefinition SortTimes(SortBenchmarkResult[] results)
        {
            var series = new LinkedSequence<ChartSeries>();
            for (int index = 0; index < SortKinds.Length; index++)
            {
                SortDataKind kind = SortKinds[index];
                SortBenchmarkResult[] points = Select(RequireResults(results), result => result.DataKind == kind);
                AddFittedSeries(series, new SeriesPoints(Describe(kind), SeriesColors[index], ToPoints(points)));
            }

            return CreateChart(SortTimesLabels, series);
        }

        /// <summary>Comparaciones contadas por tipo de datos y la función n·log₂ n sin ajuste. Tiempo O(k).</summary>
        /// <exception cref="ArgumentNullException">Si los resultados son nulos.</exception>
        public static ChartDefinition SortComparisons(SortBenchmarkResult[] results)
        {
            var series = new LinkedSequence<ChartSeries>();
            double largest = 0;
            for (int index = 0; index < SortKinds.Length; index++)
            {
                SortDataKind kind = SortKinds[index];
                SortBenchmarkResult[] points = Select(RequireResults(results), result => result.DataKind == kind);
                AddMeasured(series, new SeriesPoints(Describe(kind), SeriesColors[index], ToComparisonPoints(points)));
                largest = Math.Max(largest, LargestSize(points));
            }

            AddReferenceCurve(series, new CurveRange(0, largest));
            return CreateChart(SortComparisonsLabels, series);
        }

        /// <summary>
        /// Microsegundos por búsqueda y curva c·f(n) ajustada por estructura: f = 1, log₂ n o n. Escala
        /// logarítmica. Tiempo O(k).
        /// </summary>
        /// <exception cref="ArgumentNullException">Si los resultados son nulos.</exception>
        public static ChartDefinition SearchTimes(SearchBenchmarkResult[] results)
        {
            var series = new LinkedSequence<ChartSeries>();
            for (int index = 0; index < SearchKinds.Length; index++)
            {
                SearchStructureKind kind = SearchKinds[index];
                SearchBenchmarkResult[] points = Select(RequireResults(results), result => result.Structure == kind);
                var measured = new SeriesPoints(Describe(kind), SeriesColors[index], ToTimePoints(points, kind));
                AddFittedSeries(series, measured);
            }

            return CreateChart(SearchTimesLabels, series);
        }

        /// <summary>
        /// Comparaciones por búsqueda y su función teórica sin ajuste (escala logarítmica). Tiempo O(k).
        /// </summary>
        /// <exception cref="ArgumentNullException">Si los resultados son nulos.</exception>
        public static ChartDefinition SearchComparisons(SearchBenchmarkResult[] results)
        {
            var series = new LinkedSequence<ChartSeries>();
            for (int index = 0; index < SearchKinds.Length; index++)
            {
                SearchStructureKind kind = SearchKinds[index];
                SearchBenchmarkResult[] points = Select(RequireResults(results), result => result.Structure == kind);
                var measured = new SeriesPoints(Describe(kind), SeriesColors[index], ToComparisonPoints(points, kind));
                AddMeasured(series, measured);
                AddUnfittedCurve(series, measured);
            }

            return CreateChart(SearchComparisonsLabels, series);
        }

        private static ChartDefinition CreateChart(ChartLabels labels, LinkedSequence<ChartSeries> series)
        {
            return new ChartDefinition
            {
                Title = labels.Title,
                XAxisTitle = labels.XAxisTitle,
                YAxisTitle = labels.YAxisTitle,
                YScale = labels.YScale,
                Series = series.ToArray()
            };
        }

        // ---------- Series ----------

        // La serie medida y, si hay puntos, su curva teórica con la c que mejor ajusta TODOS los puntos medidos.
        private static void AddFittedSeries(LinkedSequence<ChartSeries> series, SeriesPoints measured)
        {
            if (measured.Points.Count == 0)
            {
                return;
            }

            AddMeasured(series, measured);
            double constant = ProportionalFit.FitConstant(measured.Points.Theoretical, measured.Points.Y);
            Func<double, double> function = measured.Points.Function;
            series.Add(CreateCurve(
                $"{measured.Name}: c·{measured.Points.FunctionName}, c = {constant:0.###E+0}",
                measured.Color,
                SampleCurve(size => constant * function(size), measured.Points.Range)));
        }

        private static void AddUnfittedCurve(LinkedSequence<ChartSeries> series, SeriesPoints measured)
        {
            if (measured.Points.Count > 0)
            {
                series.Add(CreateCurve($"{measured.Name}: {measured.Points.FunctionName} (teórica)", measured.Color,
                    SampleCurve(measured.Points.Function, measured.Points.Range)));
            }
        }

        private static void AddReferenceCurve(LinkedSequence<ChartSeries> series, CurveRange range)
        {
            if (range.To > 0)
            {
                series.Add(CreateCurve("n·log₂ n (teórica, sin ajuste)", ReferenceColor, SampleCurve(NLogN, range)));
            }
        }

        private static void AddMeasured(LinkedSequence<ChartSeries> series, SeriesPoints measured)
        {
            if (measured.Points.Count > 0)
            {
                series.Add(new ChartSeries
                {
                    Name = $"{measured.Name} (medido)",
                    Kind = ChartSeriesKind.Measured,
                    Color = measured.Color,
                    XValues = measured.Points.X,
                    YValues = measured.Points.Y
                });
            }
        }

        private static ChartSeries CreateCurve(string name, Color color, CurvePoints curve)
        {
            return new ChartSeries
            {
                Name = name,
                Kind = ChartSeriesKind.Theoretical,
                Color = color,
                XValues = curve.X,
                YValues = curve.Y
            };
        }

        // Muestras equiespaciadas de la función, para dibujarla como curva suave entre los extremos del rango.
        private static CurvePoints SampleCurve(Func<double, double> function, CurveRange range)
        {
            double[] x = new double[CurveSamples + 1];
            double[] y = new double[CurveSamples + 1];
            for (int i = 0; i <= CurveSamples; i++)
            {
                x[i] = range.From + ((range.To - range.From) * i / CurveSamples);
                y[i] = function(x[i]);
            }

            return new CurvePoints(x, y);
        }

        // ---------- Puntos medidos ----------

        // La curva de ordenamiento empieza en 0 (n·log₂ n pasa por el origen) para ver su forma completa.
        private static MeasuredPoints ToPoints(SortBenchmarkResult[] points)
        {
            var measured = new MeasuredPoints(points.Length, NLogN, "n·log₂ n");
            for (int i = 0; i < points.Length; i++)
            {
                measured.Set(i, points[i].Size, points[i].MedianMilliseconds);
            }

            return measured.StartingAtZero();
        }

        private static MeasuredPoints ToComparisonPoints(SortBenchmarkResult[] points)
        {
            var measured = new MeasuredPoints(points.Length, NLogN, "n·log₂ n");
            for (int i = 0; i < points.Length; i++)
            {
                measured.Set(i, points[i].Size, points[i].Comparisons);
            }

            return measured;
        }

        private static MeasuredPoints ToTimePoints(SearchBenchmarkResult[] points, SearchStructureKind kind)
        {
            MeasuredPoints measured = CreateSearchPoints(points.Length, kind);
            for (int i = 0; i < points.Length; i++)
            {
                measured.Set(i, points[i].Size, points[i].AverageMicrosecondsPerSearch);
            }

            return measured;
        }

        private static MeasuredPoints ToComparisonPoints(SearchBenchmarkResult[] points, SearchStructureKind kind)
        {
            MeasuredPoints measured = CreateSearchPoints(points.Length, kind);
            for (int i = 0; i < points.Length; i++)
            {
                measured.Set(i, points[i].Size, points[i].AverageComparisonsPerSearch);
            }

            return measured;
        }

        // Función teórica de UNA búsqueda en cada estructura: tabla hash O(1), ABB O(log n), secuencial O(n).
        private static MeasuredPoints CreateSearchPoints(int count, SearchStructureKind kind)
        {
            return kind switch
            {
                SearchStructureKind.HashTable => new MeasuredPoints(count, size => 1, "1"),
                SearchStructureKind.BinarySearchTree => new MeasuredPoints(count, Math.Log2, "log₂ n"),
                _ => new MeasuredPoints(count, size => size, "n")
            };
        }

        private static double LargestSize(SortBenchmarkResult[] points)
        {
            double largest = 0;
            foreach (SortBenchmarkResult point in points)
            {
                largest = Math.Max(largest, point.Size);
            }

            return largest;
        }

        // Filtra sin LINQ: primero cuenta para crear el arreglo del tamaño exacto y luego copia. Tiempo O(k).
        private static T[] Select<T>(T[] items, Predicate<T> match)
        {
            int count = 0;
            foreach (T item in items)
            {
                count += match(item) ? 1 : 0;
            }

            T[] selected = new T[count];
            int next = 0;
            foreach (T item in items)
            {
                if (match(item))
                {
                    selected[next++] = item;
                }
            }

            return selected;
        }

        private static T[] RequireResults<T>(T[] results) => results ?? throw new ArgumentNullException(
            nameof(results), "La gráfica necesita los resultados del benchmark.");

        /// <summary>Rango de n en el que se dibuja una curva teórica.</summary>
        /// <summary>Textos y escala de una gráfica: lo único que cambia entre las cuatro gráficas.</summary>
        private sealed class ChartLabels
        {
            public required string Title { get; init; }

            public required string XAxisTitle { get; init; }

            public required string YAxisTitle { get; init; }

            public required ChartScale YScale { get; init; }
        }

        private readonly record struct CurveRange(double From, double To);

        private readonly record struct CurvePoints(double[] X, double[] Y);

        /// <summary>Nombre y color de una serie medida, con sus puntos.</summary>
        private readonly record struct SeriesPoints(string Name, Color Color, MeasuredPoints Points);

        /// <summary>
        /// Puntos medidos (n, valor) y la función teórica f con la que se comparan; guarda también f(n) de cada
        /// punto, que es lo que necesita el ajuste por mínimos cuadrados.
        /// </summary>
        private sealed class MeasuredPoints
        {
            private double curveStart = double.NaN;

            public MeasuredPoints(int count, Func<double, double> function, string functionName)
            {
                X = new double[count];
                Y = new double[count];
                Theoretical = new double[count];
                Function = function;
                FunctionName = functionName;
            }

            public double[] X { get; }

            public double[] Y { get; }

            public double[] Theoretical { get; }

            public Func<double, double> Function { get; }

            public string FunctionName { get; }

            public int Count => X.Length;

            /// <summary>Desde el n más chico medido hasta el más grande, salvo que se pida empezar en 0.</summary>
            public CurveRange Range => new(double.IsNaN(curveStart) ? Minimum(X) : curveStart, Maximum(X));

            public void Set(int index, double size, double value)
            {
                X[index] = size;
                Y[index] = value;
                Theoretical[index] = Function(size);
            }

            public MeasuredPoints StartingAtZero()
            {
                curveStart = 0;
                return this;
            }

            private static double Minimum(double[] values)
            {
                double minimum = double.PositiveInfinity;
                foreach (double value in values)
                {
                    minimum = Math.Min(minimum, value);
                }

                return minimum;
            }

            private static double Maximum(double[] values)
            {
                double maximum = 0;
                foreach (double value in values)
                {
                    maximum = Math.Max(maximum, value);
                }

                return maximum;
            }
        }
    }
}
