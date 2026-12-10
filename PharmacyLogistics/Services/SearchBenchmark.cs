using System.Diagnostics;
using PharmacyLogistics.DataStructures;

namespace PharmacyLogistics.Services
{
    /// <summary>
    /// Compara el tiempo y las comparaciones de búsqueda de la tabla hash, el ABB y la búsqueda secuencial
    /// sobre las mismas claves (números de guía aleatorios con semilla fija). Por cada tamaño: se cargan las tres
    /// estructuras con el mismo arreglo, se hace una corrida de calentamiento que no cuenta y se promedian varias
    /// repeticiones medidas con <see cref="Stopwatch"/>. Cada búsqueda se verifica contra el resultado esperado.
    /// </summary>
    public sealed class SearchBenchmark
    {
        private const int WarmUpSize = 1_000;

        private readonly SearchBenchmarkSettings settings;

        /// <exception cref="ArgumentNullException">Si los parámetros son nulos.</exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Si algún tamaño, el número de búsquedas o el de repeticiones no es positivo.
        /// </exception>
        public SearchBenchmark(SearchBenchmarkSettings settings)
        {
            this.settings = settings ?? throw new ArgumentNullException(
                nameof(settings), "El benchmark de búsqueda necesita sus parámetros.");
            EnsurePositive(settings.QueryCount, "número de búsquedas");
            EnsurePositive(settings.Repetitions, "número de repeticiones");
            foreach (int size in settings.Sizes)
            {
                EnsurePositive(size, "tamaño de datos");
            }
        }

        /// <summary>
        /// Ejecuta el benchmark completo. Tiempo O(Σ n log n + r·q·n) por la búsqueda secuencial; espacio O(n).
        /// </summary>
        /// <returns>Tres resultados por tamaño, en el orden tabla hash, ABB y secuencial.</returns>
        /// <exception cref="OperationCanceledException">Si se cancela; se revisa entre repeticiones.</exception>
        public SearchBenchmarkResult[] Run(CancellationToken cancellationToken)
        {
            return Run(new IgnoredProgress(), cancellationToken);
        }

        /// <summary>Número de resultados que entrega <see cref="Run(CancellationToken)"/>: tamaños × 3.</summary>
        public int MeasurementCount => settings.Sizes.Length * 3;

        /// <summary>
        /// Igual que <see cref="Run(CancellationToken)"/>, pero entrega cada resultado en cuanto termina, para que
        /// la interfaz lo muestre sin esperar al final (y lo conserve si después se cancela).
        /// </summary>
        /// <exception cref="ArgumentNullException">Si <paramref name="progress"/> es nulo.</exception>
        /// <exception cref="OperationCanceledException">Si se cancela; se revisa entre repeticiones.</exception>
        public SearchBenchmarkResult[] Run(
            IProgress<SearchBenchmarkResult> progress, CancellationToken cancellationToken)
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

        private SearchBenchmarkResult[] MeasureAll(
            IProgress<SearchBenchmarkResult> progress, CancellationToken cancellationToken)
        {
            var results = new SearchBenchmarkResult[MeasurementCount];
            int next = 0;
            foreach (int size in settings.Sizes)
            {
                var workload = new SearchWorkload(size, settings);
                foreach (ISearchCandidate candidate in CreateCandidates(workload))
                {
                    results[next] = Measure(candidate, workload, cancellationToken);
                    progress.Report(results[next++]);
                }
            }

            return results;
        }

        /// <summary>Avance que nadie escucha: lo usa la versión sin avance.</summary>
        private sealed class IgnoredProgress : IProgress<SearchBenchmarkResult>
        {
            public void Report(SearchBenchmarkResult value)
            {
            }
        }

        // .NET compila primero una versión rápida de generar pero lenta de ejecutar, y la optimiza en segundo
        // plano cuando el método se usa durante un tiempo. Sin este calentamiento, los primeros tamaños se medirían
        // con código sin optimizar. Se busca en un conjunto pequeño durante un tiempo mínimo por estructura.
        // Fase 6: con 250 ms no alcanzaba (el ABB con 10,000 claves salía 3 veces más lento que con 100,000); por
        // omisión ahora es 1 s por estructura (SearchBenchmarkSettings.JitWarmUpDuration).
        private void WarmUpJit(CancellationToken cancellationToken)
        {
            var smallSettings = new SearchBenchmarkSettings
            {
                QueryCount = settings.QueryCount,
                Seed = settings.Seed,
                JitWarmUpDuration = TimeSpan.Zero
            };
            var workload = new SearchWorkload(WarmUpSize, smallSettings);
            foreach (ISearchCandidate candidate in CreateCandidates(workload))
            {
                long started = Stopwatch.GetTimestamp();
                while (Stopwatch.GetElapsedTime(started) < settings.JitWarmUpDuration)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    RunQueries(candidate, workload);
                }
            }
        }

        private static ISearchCandidate[] CreateCandidates(SearchWorkload workload)
        {
            return
            [
                new HashTableCandidate(workload),
                new BinarySearchTreeCandidate(workload),
                new SequentialCandidate(workload)
            ];
        }

        private SearchBenchmarkResult Measure(
            ISearchCandidate candidate, SearchWorkload workload, CancellationToken cancellationToken)
        {
            CollectConstructionGarbage();
            bool verified = RunQueries(candidate, workload);
            double totalMilliseconds = 0;
            long totalComparisons = 0;
            for (int repetition = 0; repetition < settings.Repetitions; repetition++)
            {
                cancellationToken.ThrowIfCancellationRequested();
                workload.Counter.Reset();
                long started = Stopwatch.GetTimestamp();
                verified &= RunQueries(candidate, workload);
                totalMilliseconds += Stopwatch.GetElapsedTime(started).TotalMilliseconds;
                totalComparisons += workload.Counter.Comparisons;
            }

            return CreateResult(candidate, workload, new Measurement(totalMilliseconds, totalComparisons, verified));
        }

        // Se recolecta la basura que dejó construir las estructuras, para que el GC no interrumpa la medición.
        private static void CollectConstructionGarbage()
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();
        }

        private SearchBenchmarkResult CreateResult(
            ISearchCandidate candidate, SearchWorkload workload, Measurement measurement)
        {
            double searchesMeasured = (double)settings.Repetitions * workload.Queries.Length;
            return new SearchBenchmarkResult
            {
                Structure = candidate.Kind,
                Size = workload.Keys.Length,
                QueryCount = workload.Queries.Length,
                AverageMilliseconds = measurement.TotalMilliseconds / settings.Repetitions,
                AverageComparisonsPerSearch = measurement.TotalComparisons / searchesMeasured,
                TheoreticalComplexity = candidate.TheoreticalComplexity,
                StructureDetail = candidate.Detail,
                IsVerified = measurement.IsVerified
            };
        }

        /// <summary>Totales acumulados de las repeticiones medidas de una estructura.</summary>
        private readonly record struct Measurement(double TotalMilliseconds, long TotalComparisons, bool IsVerified);

        // Ejecuta todas las búsquedas y comprueba que cada una dé el resultado esperado (encontrada o no).
        private static bool RunQueries(ISearchCandidate candidate, SearchWorkload workload)
        {
            bool allCorrect = true;
            for (int index = 0; index < workload.Queries.Length; index++)
            {
                allCorrect &= candidate.Contains(workload.Queries[index]) == workload.Expected[index];
            }

            return allCorrect;
        }

        private static void EnsurePositive(int value, string description)
        {
            if (value <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(value), value, $"El {description} del benchmark debe ser mayor que cero.");
            }
        }

        /// <summary>Claves cargadas, búsquedas y resultado esperado de cada búsqueda, para un tamaño n.</summary>
        private sealed class SearchWorkload
        {
            public SearchWorkload(int size, SearchBenchmarkSettings settings)
            {
                var random = new Random(settings.Seed);
                Keys = CreateDistinctKeys(size, random);
                Queries = new string[settings.QueryCount];
                Expected = new bool[settings.QueryCount];
                FillQueries(random);
            }

            public string[] Keys { get; }

            public string[] Queries { get; }

            public bool[] Expected { get; }

            public CountingStringComparer Counter { get; } = new();

            // Búsquedas alternadas: pares = guía existente al azar, impares = guía inexistente (prefijo distinto).
            private void FillQueries(Random random)
            {
                for (int index = 0; index < Queries.Length; index++)
                {
                    bool shouldExist = index % 2 == 0;
                    Queries[index] = shouldExist
                        ? Keys[random.Next(Keys.Length)]
                        : $"PX-{random.Next(1, 1_000_000_000):000000000}";
                    Expected[index] = shouldExist;
                }
            }

            // Guías aleatorias sin repetir; una tabla hash auxiliar descarta las repetidas en O(1).
            private static string[] CreateDistinctKeys(int size, Random random)
            {
                var keys = new string[size];
                var seen = new ChainedHashTable<string, bool>(new PolynomialStringHash(), size * 2);
                int count = 0;
                while (count < size)
                {
                    string key = $"PL-{random.Next(1, 1_000_000_000):000000000}";
                    if (!seen.ContainsKey(key))
                    {
                        seen.Add(key, true);
                        keys[count++] = key;
                    }
                }

                return keys;
            }
        }

        /// <summary>
        /// Comparador ordinal que cuenta cada comparación de claves. Las tres estructuras lo usan por igual, así que
        /// el costo del conteo (un incremento) afecta a todas en la misma proporción.
        /// </summary>
        private sealed class CountingStringComparer : IComparer<string>, IEqualityComparer<string>
        {
            private readonly PolynomialStringHash hash = new();

            public long Comparisons { get; private set; }

            public void Reset() => Comparisons = 0;

            public int Compare(string? first, string? second)
            {
                Comparisons++;
                return string.CompareOrdinal(first, second);
            }

            public bool Equals(string? first, string? second)
            {
                Comparisons++;
                return string.Equals(first, second, StringComparison.Ordinal);
            }

            // Requerido por la interfaz; la tabla hash usa su propia IHashFunction, nunca este método.
            public int GetHashCode(string key) => hash.ComputeHash(key);
        }

        private interface ISearchCandidate
        {
            SearchStructureKind Kind { get; }

            string TheoreticalComplexity { get; }

            string Detail { get; }

            bool Contains(string key);
        }

        private sealed class HashTableCandidate : ISearchCandidate
        {
            private readonly ChainedHashTable<string, string> table;

            public HashTableCandidate(SearchWorkload workload)
            {
                table = new ChainedHashTable<string, string>(new PolynomialStringHash(), 16, workload.Counter);
                foreach (string key in workload.Keys)
                {
                    table.Add(key, key);
                }
            }

            public SearchStructureKind Kind => SearchStructureKind.HashTable;

            public string TheoreticalComplexity => "O(1) promedio";

            public string Detail =>
                $"{table.Capacity} cubetas, carga {table.LoadFactor:0.00}, cadena máx. {table.LongestChainLength}";

            public bool Contains(string key) => table.ContainsKey(key);
        }

        private sealed class BinarySearchTreeCandidate : ISearchCandidate
        {
            private readonly BinarySearchTree<string, string> tree;

            public BinarySearchTreeCandidate(SearchWorkload workload)
            {
                // Las claves son aleatorias: el árbol queda balanceado en promedio sin necesidad de barajar.
                tree = new BinarySearchTree<string, string>(workload.Counter);
                foreach (string key in workload.Keys)
                {
                    tree.Insert(key, key);
                }
            }

            public SearchStructureKind Kind => SearchStructureKind.BinarySearchTree;

            public string TheoreticalComplexity => "O(log n) promedio";

            public string Detail => $"altura {tree.Height} (mínima posible {MinimumHeight(tree.Count)})";

            public bool Contains(string key) => tree.TryFind(key, out _);

            private static int MinimumHeight(int count) => (int)Math.Ceiling(Math.Log2(count + 1));
        }

        private sealed class SequentialCandidate : ISearchCandidate
        {
            private readonly string[] keys;
            private readonly CountingStringComparer comparer;

            public SequentialCandidate(SearchWorkload workload)
            {
                keys = workload.Keys;
                comparer = workload.Counter;
            }

            public SearchStructureKind Kind => SearchStructureKind.Sequential;

            public string TheoreticalComplexity => "O(n)";

            public string Detail => $"arreglo de {keys.Length} claves";

            // Recorre el arreglo hasta encontrar la clave o llegar al final (peor caso: clave inexistente, n pasos).
            public bool Contains(string key)
            {
                foreach (string candidate in keys)
                {
                    if (comparer.Equals(candidate, key))
                    {
                        return true;
                    }
                }

                return false;
            }
        }
    }
}
