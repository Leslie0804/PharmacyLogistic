namespace PharmacyLogistics.Domain
{
    /// <summary>Estado de un vehículo de la flota (versión sencilla: no se simula el movimiento).</summary>
    public enum VehicleStatus
    {
        /// <summary>En el almacén, sin carga: puede recibir un pedido.</summary>
        Available,

        /// <summary>Lleva un pedido a su farmacia destino; vuelve a estar disponible al entregarlo.</summary>
        InRoute
    }
}
