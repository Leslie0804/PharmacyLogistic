namespace PharmacyLogistics.Services
{
    /// <summary>
    /// Se lanza cuando una operación del catálogo de medicamentos no puede realizarse: clave inexistente, nombre
    /// repetido o lote inválido. El catálogo no cambia.
    /// </summary>
    public sealed class CatalogException : Exception
    {
        /// <param name="operation">Operación que falló, en español (ej.: "dar de alta el medicamento").</param>
        /// <param name="reason">Motivo, en español.</param>
        public CatalogException(string operation, string reason)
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
