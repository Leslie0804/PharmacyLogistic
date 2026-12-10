namespace PharmacyLogistics.Algorithms
{
    /// <summary>
    /// QuickSort en sitio con pivote por <b>mediana de tres</b> y partición de <b>Hoare</b>. Para no desbordar la
    /// pila de llamadas, la recursión se hace solo sobre la partición <b>menor</b> y la mayor se procesa con un ciclo.
    /// No es estable: dos elementos iguales pueden cambiar su orden relativo (los comparadores de paquetes desempatan
    /// por número de guía para que el resultado sea determinista).
    /// </summary>
    /// <remarks>
    /// Tiempo: O(n log n) promedio y con datos ya ordenados, inversos o repetidos; O(n²) en el peor caso teórico
    /// (secuencias construidas a propósito contra la mediana de tres). Espacio adicional: O(log n) en la pila.
    /// La clase no guarda estado entre llamadas: los contadores viven en un objeto <see cref="SortRun"/> por llamada.
    /// </remarks>
    /// <typeparam name="T">Tipo de los elementos a ordenar.</typeparam>
    public sealed class QuickSorter<T> : ISorter<T>
    {
        /// <summary>
        /// Ordena el arreglo de menor a mayor según el comparador y devuelve las comparaciones e intercambios.
        /// Tiempo O(n log n) promedio, O(n²) peor caso; espacio O(log n).
        /// </summary>
        /// <exception cref="ArgumentNullException">Si el arreglo o el comparador son nulos.</exception>
        public SortStatistics Sort(T[] items, IComparer<T> comparer)
        {
            if (items is null)
            {
                throw new ArgumentNullException(nameof(items), "No se puede ordenar un arreglo nulo.");
            }

            if (comparer is null)
            {
                throw new ArgumentNullException(nameof(comparer), "El ordenamiento necesita un comparador.");
            }

            var run = new SortRun(items, comparer);
            run.SortRange(0, items.Length - 1);
            return new SortStatistics(run.Comparisons, run.Swaps);
        }

        /// <summary>Una ejecución del ordenamiento: arreglo, comparador y contadores de esa llamada.</summary>
        private sealed class SortRun
        {
            // Con 3 elementos o menos, la mediana de tres ya deja el rango ordenado: no hace falta partir.
            private const int MedianOfThreeSize = 3;

            private readonly T[] items;
            private readonly IComparer<T> comparer;

            public SortRun(T[] items, IComparer<T> comparer)
            {
                this.items = items;
                this.comparer = comparer;
            }

            public long Comparisons { get; private set; }

            public long Swaps { get; private set; }

            // Invariante del ciclo: lo que queda a la izquierda de [low, high] (dentro del rango original de esta
            // llamada) es ≤ que cualquier elemento del rango, y lo de la derecha es ≥. Cada vuelta parte el rango
            // en dos; la parte menor se ordena con una llamada recursiva y la mayor se sigue procesando en el mismo
            // ciclo (eliminación de la recursión de cola). Como la parte menor tiene a lo más la mitad de los
            // elementos, la profundidad de la pila nunca pasa de log₂ n (≈ 17 con 100,000).
            public void SortRange(int low, int high)
            {
                while (high - low + 1 > MedianOfThreeSize)
                {
                    int split = Partition(low, high);
                    if (split - low < high - split)
                    {
                        SortRange(low, split);
                        low = split + 1;
                    }
                    else
                    {
                        SortRange(split + 1, high);
                        high = split;
                    }
                }

                SortSmallRange(low, high);
            }

            // Rangos de 0 a 3 elementos: con 2 o 3, ordenar las posiciones low, middle y high los deja ordenados.
            private void SortSmallRange(int low, int high)
            {
                if (low < high)
                {
                    OrderMedianOfThree(low, high);
                }
            }

            // Partición de Hoare. Al terminar, todo [low, split] es ≤ pivote y todo [split + 1, high] es ≥ pivote,
            // con low ≤ split < high, así que ninguna de las dos partes queda vacía y el ciclo siempre avanza.
            // Los índices se detienen también en elementos IGUALES al pivote: así, con muchos valores repetidos,
            // los iguales se reparten entre las dos mitades y la partición queda balanceada (no cae en O(n²)).
            private int Partition(int low, int high)
            {
                T pivot = items[OrderMedianOfThree(low, high)];
                int left = low - 1;
                int right = high + 1;
                while (true)
                {
                    left = NextNotLessThan(pivot, left);
                    right = PreviousNotGreaterThan(pivot, right);
                    if (left >= right)
                    {
                        return right;
                    }

                    Swap(left, right);
                }
            }

            // Avanza desde la izquierda hasta un elemento que NO sea menor que el pivote (está fuera de lugar o es
            // igual). No se sale del rango: la mediana de tres dejó en items[high] un valor ≥ pivote (centinela).
            private int NextNotLessThan(T pivot, int index)
            {
                do
                {
                    index++;
                }
                while (IsLess(items[index], pivot));

                return index;
            }

            // Simétrico: retrocede hasta un elemento que NO sea mayor que el pivote; items[low] ≤ pivote es el
            // centinela que impide salir del rango.
            private int PreviousNotGreaterThan(T pivot, int index)
            {
                do
                {
                    index--;
                }
                while (IsLess(pivot, items[index]));

                return index;
            }

            // Mediana de tres: ordena items[low], items[middle] e items[high] entre sí y devuelve middle, cuyo valor
            // es la mediana. Con datos ya ordenados o inversos, la mediana es el elemento central y la partición
            // queda a la mitad; con un pivote fijo en un extremo, esos casos serían O(n²).
            private int OrderMedianOfThree(int low, int high)
            {
                int middle = low + ((high - low) / 2);
                SwapIfGreater(low, middle);
                SwapIfGreater(low, high);
                SwapIfGreater(middle, high);
                return middle;
            }

            private void SwapIfGreater(int first, int second)
            {
                if (IsLess(items[second], items[first]))
                {
                    Swap(first, second);
                }
            }

            private bool IsLess(T first, T second)
            {
                Comparisons++;
                return comparer.Compare(first, second) < 0;
            }

            private void Swap(int first, int second)
            {
                Swaps++;
                (items[first], items[second]) = (items[second], items[first]);
            }
        }
    }
}
