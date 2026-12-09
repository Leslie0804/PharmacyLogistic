namespace PharmacyLogistics.DataStructures
{
    /// <summary>
    /// Se lanza al insertar una clave que ya existe en una estructura de claves únicas.
    /// </summary>
    public sealed class DuplicateKeyException : Exception
    {
        /// <param name="keyText">Clave repetida, como texto.</param>
        /// <param name="structureDescription">Estructura afectada, en español (por ejemplo, "la tabla hash").</param>
        public DuplicateKeyException(string keyText, string structureDescription)
            : base($"No se pudo insertar la clave '{keyText}' porque ya existe en {structureDescription}.")
        {
            KeyText = keyText;
            StructureDescription = structureDescription;
        }

        /// <summary>Clave que se intentó insertar.</summary>
        public string KeyText { get; }

        /// <summary>Estructura en la que ya existía la clave.</summary>
        public string StructureDescription { get; }
    }
}
