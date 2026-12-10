using System.Diagnostics;
using PharmacyLogistics.Algorithms;

namespace PharmacyLogistics.Services
{
    /// <summary>
    /// Mide el tiempo, las comparaciones y los intercambios de un ordenamiento con datos aleatorios, ordenados e
    /// inversos (semilla fija). Por cada tamaño y tipo de datos: una corrida de calentamiento que no cuenta y varias
    /// repeticiones medidas con <see cref="Stopwatch"/>, cada una sobre una copia idéntica del mismo arreglo. Se
    /// reporta la mediana de los tiempos y cada corrida se verifica contra el resultado ordenado esperado.
    /// </summary>
    /// <remarks>
    /// El tiempo medido es tiempo transcurrido, pero el ordenamiento corre en un solo hilo y sin esperas (no lee
    /// archivos ni red), así que equivale al tiempo de CPU de ese hilo.
    /// </remarks>
    public sealed class SortBenchmark
    {
        private const int MinimumSize = 2;
        private const int WarmUpSize = 10_000;
        private const string TheoreticalComplexity = "O(n log n)";
        private static readonly SortDataKind[] DataKinds =
            [SortDataKind.Random, SortDataKind.Sorted, SortDataKind.Reversed];
        private static readonly IComparer<int> Ascending = Comparer<int>.Default;

        private readonly SortBenchmarkSettings settings;
        private readonly ISorter<int> sorter;

        /// <exception cref="ArgumentNullException">Si los parámetros o el ordenamiento son nulos.</exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Si algún tamaño es menor que 2, el número de repeticiones no es positivo o el calentamiento es negativo.
        /// </exception>
        public SortBenchmark(SortBenchmarkSettings settings, ISorter<int> sorter)
        {
            this.settings = settings ?? throw new ArgumentNullException(
                nameof(settings), "El benchmark de ordenamiento necesita sus parámetros.");
            this.sorter = sorter ?? throw new ArgumentNullException(
                nameof(sorter), "El benchmark de ordenamiento necesita el algoritmo que va a medir.");
            RequireValidSettings(settings);
        }

        /// <summary>Número de resultados que entrega <see cref="Run"/>: tamaños × tipos de datos.</summary>
        public int MeasurementCount => settings.Sizes.Length * DataKinds.Length;

        /// <summary>
        /// Ejecuta el benchmark completo. Tiempo O(r · Σ n log n) promedio; espacio O(n) del tamaño mayor.
        /// </summary>
        /// <param name="progress">
        /// Recibe cada resultado en cuanto termina su medición, para mostrarlo sin esperar al final.
        /// </param>
        /// <returns>Tres resultados por tamaño, en el orden aleatorio, ordenado e inverso.</returns>
        /// <exception cref="ArgumentNullException">Si <paramref name="progress"/> es nulo.</exception>
        /// <exception cref="OperationCanceledException">Si se cancela; se revisa antes de cada corrida.</exception>
        public SortBenchmarkResult[] Run(IProgress<SortBenchmarkResult> progress, CancellationToken cancellationToken)
        {
            if (progress is null)
            {
                throw new ArgumentNullException(nameof(progress), "El benchmark necesita dónde reportar su avance.");
            }

            using (MeasurementPriority.Raise())
            {
                WarmUpJit(cancellationToken);
                return MeasureAll(progress, cancellationToken);
            }
        }

        private SortBenchmarkResult[] MeasureAll(
            IProgress<SortBenchmarkResult> progress, CancellationToken cancellationToken)
        {
            var results = new SortBenchmarkResult[MeasurementCount];
            int completed = 0;
            foreach (int size in settings.Sizes)
            {
                var workload = new SortWorkload(size, settings.Seed);
                foreach (SortDataKind dataKind in DataKinds)
                {
                    results[completed] = Measure(workload, dataKind, cancellationToken);
                    progress.Report(results[completed++]);
                }
            }

            return results;
        }

        // .NET compila primero una versión rápida de generar pero lenta de ejecutar y la reemplaza en segundo plano
        // (en varios niveles) cuando el método se usa un tiempo. Con 250 ms y 1,000 elementos no alcanzaba: se
        // midieron tiempos hasta 5 veces mayores que con el código final. Por eso, por omisión, 1 s con 10,000
        // elementos y los tres tipos de datos.
        private void WarmUpJit(CancellationToken cancellationToken)
        {
            var workload = new SortWorkload(WarmUpSize, settings.Seed);
            long started = Stopwatch.GetTimestamp();
            for (int round = 0; Stopwatch.GetElapsedTime(started) < settings.JitWarmUpDuration; round++)
            {
                cancellationToken.ThrowIfCancellationRequested();
                sorter.Sort(workload.PrepareCopy(DataKinds[round % DataKinds.Length]), Ascending);
            }
        }

        // La primera corrida es el calentamiento de este tamaño: se verifica, pero su tiempo no se cuenta. Sus
        // comparaciones e intercambios son los de todas las corridas, porque el ordenamiento es determinista.
        private SortBenchmarkResult Measure(
            SortWorkload workload, SortDataKind dataKind, CancellationToken cancellationToken)
        {
            TimedRun warmUp = RunOnce(workload, dataKind);
            bool verified = warmUp.IsVerified;
            double[] milliseconds = new double[settings.Repetitions];
            for (int repetition = 0; repetition < milliseconds.Length; repetition++)
            {
                cancellationToken.ThrowIfCancellationRequested();
                TimedRun run = RunOnce(workload, dataKind);
                milliseconds[repetition] = run.Milliseconds;
                verified &= run.IsVerified;
            }

            return CreateResult(new Measurement
            {
                Size = workload.Size, DataKind = dataKind, Milliseconds = milliseconds,
                Statistics = warmUp.Statistics, IsVerified = verified
            });
        }

        // Solo se mide la llamada a Sort: la copia de los datos, la limpieza de memoria y la verificación quedan
        // fuera del cronómetro.
        private TimedRun RunOnce(SortWorkload workload, SortDataKind dataKind)
        {
            int[] buffer = workload.PrepareCopy(dataKind);
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();
            long started = Stopwatch.GetTimestamp();
            SortStatistics statistics = sorter.Sort(buffer, Ascending);
            double milliseconds = Stopwatch.GetElapsedTime(started).TotalMilliseconds;
            return new TimedRun(milliseconds, statistics, workload.MatchesSorted(buffer));
        }

        private SortBenchmarkResult CreateResult(Measurement measurement)
        {
            TimeSummary times = TimeSummary.Of(measurement.Milliseconds);
            return new SortBenchmarkResult
            {
                Algorithm = settings.AlgorithmName,
                Size = measurement.Size,
                DataKind = measurement.DataKind,
                Repetitions = measurement.Milliseconds.Length,
                MedianMilliseconds = times.Median,
                AverageMilliseconds = times.Average,
                MinimumMilliseconds = times.Minimum,
                MaximumMilliseconds = times.Maximum,
                Comparisons = measurement.Statistics.Comparisons,
                Swaps = measurement.Statistics.Swaps,
                TheoreticalComplexity = TheoreticalComplexity,
                IsVerified = measurement.IsVerified
            };
        }

        private static void RequireValidSettings(SortBenchmarkSettings settings)
        {
            EnsureAtLeast(settings.Repetitions, 1, "número de repeticiones");
            foreach (int size in settings.Sizes)
            {
                EnsureAtLeast(size, MinimumSize, "tamaño de datos");
            }

            if (settings.JitWarmUpDuration < TimeSpan.Zero)
            {
                throw new ArgumentOutOfRangeException(nameof(settings), settings.JitWarmUpDuration,
                    "La duración del calentamiento del benchmark no puede ser negativa.");
            }
        }

        private static void EnsureAtLeast(int value, int minimum, string description)
        {
            if (value < minimum)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(value), value, $"El {description} del benchmark debe ser al menos {minimum}.");
            }
        }

        /// <summary>Una corrida medida: tiempo, operaciones y si el resultado fue el esperado.</summary>
        private readonly record struct TimedRun(double Milliseconds, SortStatistics Statistics, bool IsVerified);

        /// <summary>Lo medido para un tamaño y un tipo de datos, antes de armar el resultado.</summary>
        private sealed class Measurement
        {
            public required int Size { get; init; }

            public required SortDataKind DataKind { get; init; }

            public required double[] Milliseconds { get; init; }

            public required SortStatistics Statistics { get; init; }

            public required bool IsVerified { get; init; }
        }

        /// <summary>Mediana, promedio, mínimo y máximo de los tiempos de las repeticiones.</summary>
        private sealed class TimeSummary
        {
            public required double Median { get; init; }

            public required double Average { get; init; }

            public required double Minimum { get; init; }

            public required double Maximum { get; init; }

            // Se ordena una copia con nuestro QuickSort (5 valores) para tomar la mediana, el mínimo y el máximo.
            public static TimeSummary Of(double[] milliseconds)
            {
                double[] ordered = (double[])milliseconds.Clone();
                new QuickSorter<double>().Sort(ordered, Comparer<double>.Default);
                return new TimeSummary
                {
                    Median = MedianOf(ordered),
                    Average = AverageOf(ordered),
                    Minimum = ordered[0],
                    Maximum = ordered[^1]
                };
            }

            private static double AverageOf(double[] values)
            {
                double total = 0;
                foreach (double value in values)
                {
                    total += value;
                }

                return total / values.Length;
            }

            // Con un número par de repeticiones, la mediana es el promedio de los dos valores centrales.
            private static double MedianOf(double[] ordered)
            {
                int middle = ordered.Length / 2;
                return ordered.Length % 2 == 1 ? ordered[middle] : (ordered[middle - 1] + ordered[middle]) / 2;
            }
        }

        /// <summary>
        /// Los tres arreglos de un tamaño n, con exactamente los mismos valores: ordenado (sumas acumuladas de
        /// saltos aleatorios de 0 a 99, así que hay algunos repetidos), aleatorio (el ordenado revuelto con
        /// Fisher-Yates) e inverso. El ordenado se construye ya ordenado, sin usar el algoritmo que se mide, y
        /// sirve como resultado esperado para verificar cada corrida.
        /// </summary>
        private sealed class SortWorkload
        {
            private const int MaximumGap = 100;

            private readonly int[] sorted;
            private readonly int[] shuffled;
            private readonly int[] reversed;

            // Arreglo de trabajo que recibe cada copia: se reutiliza para no crear 100,000 enteros por corrida.
            private readonly int[] buffer;

            public SortWorkload(int size, int seed)
            {
                var random = new Random(seed);
                sorted = CreateSorted(size, random);
                shuffled = CreateShuffled(sorted, random);
                reversed = CreateReversed(sorted);
                buffer = new int[size];
            }

            public int Size => sorted.Length;

            // Copia los datos originales del tipo pedido al arreglo de trabajo y lo devuelve para ordenarlo.
            public int[] PrepareCopy(SortDataKind dataKind)
            {
                Array.Copy(SourceOf(dataKind), buffer, Size);
                return buffer;
            }

            public bool MatchesSorted(int[] result)
            {
                for (int i = 0; i < Size; i++)
                {
                    if (result[i] != sorted[i])
                    {
                        return false;
                    }
                }

                return true;
            }

            private int[] SourceOf(SortDataKind dataKind)
            {
                return dataKind switch
                {
                    SortDataKind.Random => shuffled,
                    SortDataKind.Sorted => sorted,
                    SortDataKind.Reversed => reversed,
                    _ => throw new ArgumentOutOfRangeException(
                        nameof(dataKind), dataKind, "Tipo de datos de benchmark desconocido.")
                };
            }

            private static int[] CreateSorted(int size, Random random)
            {
                int[] items = new int[size];
                int value = 0;
                for (int i = 0; i < size; i++)
                {
                    value += random.Next(MaximumGap);
                    items[i] = value;
                }

                return items;
            }

            private static int[] CreateShuffled(int[] source, Random random)
            {
                int[] items = (int[])source.Clone();
                for (int i = items.Length - 1; i > 0; i--)
                {
                    int other = random.Next(i + 1);
                    (items[i], items[other]) = (items[other], items[i]);
                }

                return items;
            }

            private static int[] CreateReversed(int[] source)
            {
                int[] items = new int[source.Length];
                for (int i = 0; i < source.Length; i++)
                {
                    items[i] = source[source.Length - 1 - i];
                }

                return items;
            }
        }
    }
}
