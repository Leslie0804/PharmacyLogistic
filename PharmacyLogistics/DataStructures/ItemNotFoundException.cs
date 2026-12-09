namespace PharmacyLogistics.DataStructures
{
    /// <summary>
    /// Se lanza cuando una operación necesita un elemento que no existe en la estructura.
    /// </summary>
    public sealed class ItemNotFoundException : Exception
    {
        /// <param name="operation">Descripción en español de la operación que falló.</param>
        public ItemNotFoundException(string operation)
            : base($"No se pudo {operation}: el elemento solicitado no existe en la estructura.")
        {
            Operation = operation;
        }

        /// <summary>Operación que no encontró el elemento.</summary>
        public string Operation { get; }
    }
}
