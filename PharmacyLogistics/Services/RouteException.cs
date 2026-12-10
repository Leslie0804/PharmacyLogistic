namespace PharmacyLogistics.Services
{
    /// <summary>
    /// Se lanza cuando una operación de rutas no puede realizarse: nodo o tramo inexistente, tramo ya cerrado o
    /// abierto, o consulta de distancia sobre una ruta inexistente. El estado no cambia.
    /// </summary>
    public sealed class RouteException : Exception
    {
        /// <param name="operation">Operación que falló, en español (ej.: "cerrar el tramo").</param>
        /// <param name="reason">Motivo, en español.</param>
        public RouteException(string operation, string reason)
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
