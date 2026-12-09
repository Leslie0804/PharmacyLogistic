namespace PharmacyLogistics.Domain
{
    /// <summary>
    /// Se lanza al intentar cargar en un vehículo un paquete que supera su capacidad disponible.
    /// </summary>
    public sealed class CapacityExceededException : Exception
    {
        /// <summary>Crea el error de capacidad excedida con la placa y los kilos pedidos y disponibles.</summary>
        public CapacityExceededException(string plate, double requestedKg, double availableKg)
            : base($"No se puede cargar el vehículo {plate}: el paquete pesa {requestedKg:0.##} kg " +
                   $"y solo quedan {availableKg:0.##} kg disponibles.")
        {
            Plate = plate;
            RequestedKg = requestedKg;
            AvailableKg = availableKg;
        }

        /// <summary>Placa del vehículo.</summary>
        public string Plate { get; }

        /// <summary>Peso del paquete que se intentó cargar, en kg.</summary>
        public double RequestedKg { get; }

        /// <summary>Capacidad que quedaba disponible, en kg.</summary>
        public double AvailableKg { get; }
    }
}
