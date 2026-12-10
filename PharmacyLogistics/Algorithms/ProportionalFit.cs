namespace PharmacyLogistics.Algorithms
{
    /// <summary>
    /// Ajuste por mínimos cuadrados del modelo y ≈ c·f(x), una recta que pasa por el origen: se usa para encontrar la
    /// constante oculta c de la notación O a partir de las mediciones (por ejemplo, t(n) ≈ c·n·log₂ n).
    /// </summary>
    public static class ProportionalFit
    {
        /// <summary>
        /// Devuelve la c que minimiza la suma de los errores al cuadrado Σ (yᵢ − c·fᵢ)². Derivando e igualando a
        /// cero: c = Σ fᵢ·yᵢ / Σ fᵢ². Tiempo O(k) y espacio O(1), con k = número de puntos.
        /// </summary>
        /// <param name="theoretical">Valores de la función teórica fᵢ = f(xᵢ) en cada punto medido.</param>
        /// <param name="measured">Valores medidos yᵢ, en el mismo orden.</param>
        /// <exception cref="ArgumentNullException">Si algún arreglo es nulo.</exception>
        /// <exception cref="ArgumentException">
        /// Si los arreglos están vacíos, tienen distinto tamaño o todos los fᵢ son cero (no hay recta que ajustar).
        /// </exception>
        public static double FitConstant(double[] theoretical, double[] measured)
        {
            RequireSamePoints(theoretical, measured);
            double crossProducts = 0;
            double squares = 0;
            for (int i = 0; i < theoretical.Length; i++)
            {
                crossProducts += theoretical[i] * measured[i];
                squares += theoretical[i] * theoretical[i];
            }

            if (squares == 0)
            {
                throw new ArgumentException(
                    "No se puede ajustar la constante: todos los valores teóricos son cero.", nameof(theoretical));
            }

            return crossProducts / squares;
        }

        private static void RequireSamePoints(double[] theoretical, double[] measured)
        {
            if (theoretical is null || measured is null)
            {
                throw new ArgumentNullException(
                    theoretical is null ? nameof(theoretical) : nameof(measured), "El ajuste necesita los puntos.");
            }

            if (theoretical.Length == 0 || theoretical.Length != measured.Length)
            {
                throw new ArgumentException(
                    "El ajuste necesita al menos un punto y el mismo número de valores teóricos y medidos.",
                    nameof(measured));
            }
        }
    }
}
