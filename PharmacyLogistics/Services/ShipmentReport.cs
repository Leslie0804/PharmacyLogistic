using System.Diagnostics.CodeAnalysis;
using PharmacyLogistics.Domain;

namespace PharmacyLogistics.Services
{
    /// <summary>Resultado de buscar un envío por su número de guía: el paquete, su estado y su vehículo.</summary>
    public sealed class ShipmentReport
    {
        private readonly Vehicle? vehicle;

        private ShipmentReport(Package package, ShipmentStatus status, Vehicle? vehicle)
        {
            Package = package ?? throw new ArgumentNullException(nameof(package), "El reporte necesita el paquete.");
            Status = status;
            this.vehicle = vehicle;
        }

        public Package Package { get; }

        public ShipmentStatus Status { get; }

        /// <summary>Solo para envíos en almacén: true si aún está en recepción (falta clasificarlo).</summary>
        public bool IsAwaitingClassification { get; private init; }

        public Order Order => Package.Order;

        /// <summary>Envío en almacén, en el buffer de recepción. Tiempo O(1).</summary>
        public static ShipmentReport InReception(Package package) =>
            new(package, ShipmentStatus.InWarehouse, null) { IsAwaitingClassification = true };

        /// <summary>Envío en almacén, en la cola de despacho. Tiempo O(1).</summary>
        public static ShipmentReport InQueue(Package package) => new(package, ShipmentStatus.InWarehouse, null);

        /// <summary>Envío ya despachado: en camino o entregado, según el registro. Tiempo O(1).</summary>
        /// <exception cref="ArgumentNullException">Si el registro es nulo.</exception>
        public static ShipmentReport Dispatched(DispatchRecord record)
        {
            if (record is null)
            {
                throw new ArgumentNullException(nameof(record), "Un envío despachado necesita su registro.");
            }

            return new ShipmentReport(record.Package, record.Status, record.Vehicle);
        }

        /// <summary>Devuelve el vehículo si el envío ya se despachó. Tiempo O(1), espacio O(1).</summary>
        public bool TryGetVehicle([MaybeNullWhen(false)] out Vehicle assignedVehicle)
        {
            assignedVehicle = vehicle;
            return assignedVehicle is not null;
        }
    }
}
