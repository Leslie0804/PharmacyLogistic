namespace PharmacyLogistics.Services
{
    /// <summary>
    /// Se lanza cuando una operación de despacho no puede realizarse: cola o buffer vacíos, buffer lleno,
    /// ningún vehículo compatible, nada que revertir o un pedido incompleto. El estado no cambia.
    /// </summary>
    public sealed class DispatchException : Exception
    {
        /// <param name="operation">Operación que falló, en español (ej.: "despachar el siguiente pedido").</param>
        /// <param name="reason">Motivo, en español.</param>
        public DispatchException(string operation, string reason)
            : base($"No se pudo {operation}: {reason}.")
        {
            Operation = operation;
            Reason = reason;
        }

        /// <summary>Operación que falló.</summary>
        public string Operation { get; }

        /// <summary>Motivo del fallo.</summary>
        public string Reason { get; }
    }
}
