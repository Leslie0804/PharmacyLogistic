namespace PharmacyLogistics.Domain
{
    /// <summary>
    /// Función de un nodo dentro de la red logística, según la jerarquía de abasto:
    /// Fábrica → Almacén → Farmacia.
    /// </summary>
    public enum NodeType
    {
        /// <summary>Fábrica que surte a sus almacenes.</summary>
        Factory,

        /// <summary>Almacén que surte a las farmacias de su zona.</summary>
        Warehouse,

        /// <summary>Farmacia: es quien hace los pedidos y donde se entregan.</summary>
        Pharmacy
    }
}
