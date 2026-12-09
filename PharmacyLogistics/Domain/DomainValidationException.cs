namespace PharmacyLogistics.Domain
{
    /// <summary>
    /// Se lanza cuando un dato o una operación del dominio no cumple sus reglas.
    /// El mensaje indica qué dato se validó y por qué falló.
    /// </summary>
    public sealed class DomainValidationException : Exception
    {
        /// <param name="subject">Dato u operación afectados, en español (por ejemplo, "peso del medicamento").</param>
        /// <param name="reason">Motivo del rechazo, en español.</param>
        public DomainValidationException(string subject, string reason)
            : base($"Dato inválido en {subject}: {reason}.")
        {
            Subject = subject;
            Reason = reason;
        }

        /// <summary>Dato u operación que no cumplió la regla.</summary>
        public string Subject { get; }

        /// <summary>Motivo del rechazo.</summary>
        public string Reason { get; }
    }
}
