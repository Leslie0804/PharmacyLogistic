namespace PharmacyLogistics.Services
{
    /// <summary>
    /// Se lanza cuando no se puede leer o escribir un archivo JSON: no existe, no se puede abrir o su contenido no
    /// es JSON válido para el tipo pedido.
    /// </summary>
    public sealed class JsonFileException : Exception
    {
        /// <param name="operation">Operación que falló, en español (ej.: "leer el archivo JSON").</param>
        /// <param name="reason">Motivo, en español.</param>
        /// <param name="innerException">Excepción original, si la hay.</param>
        public JsonFileException(string operation, string reason, Exception? innerException = null)
            : base($"No se pudo {operation}: {reason}.", innerException)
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
