namespace PharmacyLogistics.Domain
{
    /// <summary>
    /// Reglas de validación compartidas por las entidades del dominio. Cada método valida un valor y
    /// lo devuelve listo para asignarse; si no cumple la regla, lanza <see cref="DomainValidationException"/>.
    /// </summary>
    public static class DomainRules
    {
        /// <summary>Exige que la referencia no sea nula. Tiempo O(1), espacio O(1).</summary>
        public static T RequireNotNull<T>(T? value, string subject)
            where T : class
        {
            return value ?? throw new DomainValidationException(subject, "es obligatorio");
        }

        /// <summary>Exige texto no vacío y lo devuelve sin espacios sobrantes. Tiempo O(n), espacio O(n).</summary>
        public static string RequireText(string? value, string subject)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new DomainValidationException(subject, "no puede estar vacío");
            }

            return value.Trim();
        }

        /// <summary>Exige un número finito mayor que cero. Tiempo O(1), espacio O(1).</summary>
        public static double RequirePositive(double value, string subject)
        {
            if (!double.IsFinite(value) || value <= 0)
            {
                throw new DomainValidationException(subject, "debe ser un número mayor que cero");
            }

            return value;
        }

        /// <summary>Exige un importe mayor que cero. Tiempo O(1), espacio O(1).</summary>
        public static decimal RequirePositive(decimal value, string subject)
        {
            if (value <= 0)
            {
                throw new DomainValidationException(subject, "debe ser mayor que cero");
            }

            return value;
        }

        /// <summary>Exige un entero mayor que cero. Tiempo O(1), espacio O(1).</summary>
        public static long RequirePositive(long value, string subject)
        {
            if (value <= 0)
            {
                throw new DomainValidationException(subject, "debe ser mayor que cero");
            }

            return value;
        }

        /// <summary>Exige un número finito (no NaN ni infinito). Tiempo O(1), espacio O(1).</summary>
        public static double RequireFinite(double value, string subject)
        {
            if (!double.IsFinite(value))
            {
                throw new DomainValidationException(subject, "debe ser un número válido");
            }

            return value;
        }

        /// <summary>Exige un código postal mexicano de exactamente 5 dígitos. Tiempo O(1), espacio O(1).</summary>
        public static string RequirePostalCode(string? value, string subject)
        {
            string text = RequireText(value, subject);
            if (!IsFiveDigits(text))
            {
                throw new DomainValidationException(subject, "debe tener exactamente 5 dígitos");
            }

            return text;
        }

        /// <summary>
        /// Exige un nodo de tipo farmacia (RN-05: los pedidos los hacen y los reciben las farmacias).
        /// Tiempo O(1), espacio O(1).
        /// </summary>
        public static DistributionNode RequirePharmacy(DistributionNode? node, string subject)
        {
            if (RequireNotNull(node, subject).NodeType != NodeType.Pharmacy)
            {
                throw new DomainValidationException(subject, "debe ser una farmacia de la red");
            }

            return node!;
        }

        /// <summary>Exige un entero mayor o igual que cero. Tiempo O(1), espacio O(1).</summary>
        public static int RequireNotNegative(int value, string subject)
        {
            if (value < 0)
            {
                throw new DomainValidationException(subject, "no puede ser negativo");
            }

            return value;
        }

        /// <summary>Exige que el valor pertenezca a la enumeración. Tiempo O(1), espacio O(1).</summary>
        public static TEnum RequireDefined<TEnum>(TEnum value, string subject)
            where TEnum : struct, Enum
        {
            if (!Enum.IsDefined(value))
            {
                throw new DomainValidationException(subject, "tiene un valor no reconocido");
            }

            return value;
        }

        private static bool IsFiveDigits(string text)
        {
            if (text.Length != 5)
            {
                return false;
            }

            foreach (char character in text)
            {
                if (!char.IsAsciiDigit(character))
                {
                    return false;
                }
            }

            return true;
        }
    }
}
