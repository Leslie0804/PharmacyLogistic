namespace PharmacyLogistics.DataStructures
{
    /// <summary>
    /// Función hash polinomial para cadenas: h = c₀·31^(k−1) + c₁·31^(k−2) + … + c₍k−1₎, calculada con el
    /// método de Horner. No usa la función hash integrada de .NET y es determinista entre ejecuciones.
    /// </summary>
    /// <remarks>
    /// Por qué funciona: cada carácter se multiplica por una potencia distinta de 31, así que la posición importa
    /// ("PL-12" y "PL-21" dan valores distintos). 31 es primo e impar, lo que reparte bien los valores al tomar
    /// el residuo con la capacidad de la tabla. El desbordamiento de int es intencional (aritmética módulo 2³²).
    /// </remarks>
    public sealed class PolynomialStringHash : IHashFunction<string>
    {
        private const int Base = 31;

        /// <summary>Calcula el hash no negativo de la cadena. Tiempo O(k), espacio O(1), k = longitud.</summary>
        /// <exception cref="ArgumentNullException">Si la clave es nula.</exception>
        public int ComputeHash(string key)
        {
            if (key is null)
            {
                throw new ArgumentNullException(nameof(key), "No se puede calcular el hash de una clave nula.");
            }

            int hash = 0;
            foreach (char character in key)
            {
                // Horner: multiplicar lo acumulado por la base y sumar el siguiente carácter.
                hash = unchecked(hash * Base + character);
            }

            // Se apaga el bit de signo para que el resultado sea un índice válido (no negativo).
            return hash & int.MaxValue;
        }
    }
}
