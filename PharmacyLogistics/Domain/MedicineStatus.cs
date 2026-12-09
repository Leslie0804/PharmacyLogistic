namespace PharmacyLogistics.Domain
{
    /// <summary>Estado de un medicamento según su existencia vigente (sin contar lotes caducados).</summary>
    public enum MedicineStatus
    {
        /// <summary>Tiene al menos una unidad vigente que se puede surtir.</summary>
        Available,

        /// <summary>No le quedan unidades vigentes.</summary>
        OutOfStock
    }
}
