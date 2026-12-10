namespace PharmacyLogistics.Services
{
    /// <summary>Estado de un paquete dentro del flujo de despacho.</summary>
    public enum ShipmentStatus
    {
        /// <summary>En almacén: registrado, en el buffer de recepción o en la cola de despacho.</summary>
        InWarehouse = 0,

        /// <summary>En camino: cargado en un vehículo que va a la farmacia.</summary>
        InTransit = 1,

        /// <summary>Entregado en la farmacia.</summary>
        Delivered = 2
    }
}
