namespace PharmacyLogistics.DataStructures
{
    /// <summary>
    /// Se lanza al intentar extraer o consultar un elemento de una estructura que no tiene elementos.
    /// </summary>
    public sealed class EmptyStructureException : Exception
    {
        /// <param name="operation">Operación que falló, en español (por ejemplo, "extraer el pedido").</param>
        /// <param name="structureDescription">Estructura afectada, en español (por ejemplo, "la pila").</param>
        public EmptyStructureException(string operation, string structureDescription)
            : base($"No se pudo {operation} porque {structureDescription} no tiene elementos.")
        {
            Operation = operation;
            StructureDescription = structureDescription;
        }

        /// <summary>Operación que falló.</summary>
        public string Operation { get; }

        /// <summary>Estructura que estaba vacía.</summary>
        public string StructureDescription { get; }
    }
}
