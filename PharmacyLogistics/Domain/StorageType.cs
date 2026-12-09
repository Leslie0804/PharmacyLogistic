namespace PharmacyLogistics.Domain
{
    /// <summary>Condición de almacenamiento y manejo que exige un medicamento.</summary>
    public enum StorageType
    {
        /// <summary>Temperatura ambiente.</summary>
        Ambient,

        /// <summary>Requiere cadena de frío.</summary>
        Refrigerated,

        /// <summary>Medicamento controlado: requiere resguardo y trazabilidad adicionales.</summary>
        Controlled
    }
}
