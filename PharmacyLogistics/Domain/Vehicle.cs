using System.Diagnostics.CodeAnalysis;
using PharmacyLogistics.DataStructures;

namespace PharmacyLogistics.Domain
{
    /// <summary>
    /// Vehículo de la flota. Su carga se guarda en una secuencia enlazada propia (memoria dinámica)
    /// y nunca puede superar la capacidad en kg.
    /// </summary>
    /// <remarks>
    /// RN-09: un vehículo lleva un solo pedido por viaje. Está "En ruta" mientras lleva un paquete y vuelve a
    /// "Disponible" cuando lo descarga (al entregarlo o al revertir el despacho). El estado se deduce de la carga,
    /// así nunca puede quedar desincronizado al revertir operaciones.
    /// </remarks>
    public sealed class Vehicle
    {
        private readonly LinkedSequence<Package> load = new();

        // Constructor privado: los vehículos se crean con CreateStandard o CreateRefrigerated,
        // así el tipo queda explícito sin recibir un argumento booleano.
        private Vehicle(string plate, double capacityKg)
        {
            Plate = DomainRules.RequireText(plate, "placa del vehículo");
            CapacityKg = DomainRules.RequirePositive(capacityKg, "capacidad del vehículo");
        }

        public string Plate { get; }

        public double CapacityKg { get; }

        public bool IsRefrigerated { get; private init; }

        public double CurrentLoadKg { get; private set; }

        public double AvailableCapacityKg => CapacityKg - CurrentLoadKg;

        public int PackageCount => load.Count;

        /// <summary>Disponible si no lleva carga; En ruta si lleva un pedido. Tiempo O(1).</summary>
        public VehicleStatus Status => load.IsEmpty ? VehicleStatus.Available : VehicleStatus.InRoute;

        /// <summary>
        /// Devuelve la farmacia a la que va el vehículo si está en ruta. Tiempo O(p), espacio O(p).
        /// </summary>
        public bool TryGetDestination([MaybeNullWhen(false)] out DistributionNode destination)
        {
            destination = load.IsEmpty ? null : load.ToArray()[0].Destination;
            return destination is not null;
        }

        /// <summary>Crea un vehículo sin refrigeración. Tiempo O(1), espacio O(1).</summary>
        public static Vehicle CreateStandard(string plate, double capacityKg) => new(plate, capacityKg);

        /// <summary>Crea un vehículo refrigerado, apto para la cadena de frío. Tiempo O(1), espacio O(1).</summary>
        public static Vehicle CreateRefrigerated(string plate, double capacityKg)
        {
            return new Vehicle(plate, capacityKg) { IsRefrigerated = true };
        }

        /// <summary>Carga un paquete. Tiempo O(p), espacio O(1), p = paquetes cargados.</summary>
        /// <exception cref="DomainValidationException">
        /// Si ya está cargado o requiere cadena de frío y el vehículo no es refrigerado.
        /// </exception>
        /// <exception cref="CapacityExceededException">Si el peso supera la capacidad disponible.</exception>
        public void Load(Package package)
        {
            EnsureCanLoad(DomainRules.RequireNotNull(package, "paquete a cargar"));
            load.Add(package);
            CurrentLoadKg += package.WeightKg;
        }

        /// <summary>Descarga un paquete. Tiempo O(p), espacio O(1).</summary>
        /// <exception cref="DomainValidationException">Si el paquete no está cargado en este vehículo.</exception>
        public void Unload(Package package)
        {
            DomainRules.RequireNotNull(package, "paquete a descargar");
            if (!load.TryRemove(package))
            {
                throw new DomainValidationException(
                    LoadSubject, $"el paquete {package.TrackingNumber} no está cargado");
            }

            CurrentLoadKg -= package.WeightKg;
        }

        /// <summary>
        /// Indica si el paquete puede cargarse sin violar RN-01 (cadena de frío), RN-02 (capacidad), RN-03
        /// (paquete repetido) ni RN-09 (solo vehículos disponibles). Tiempo O(1), espacio O(1).
        /// </summary>
        public bool CanLoad(Package package)
        {
            DomainRules.RequireNotNull(package, "paquete a evaluar");
            bool meetsColdChain = !package.RequiresColdChain || IsRefrigerated;
            return Status == VehicleStatus.Available && meetsColdChain && package.WeightKg <= AvailableCapacityKg;
        }

        /// <summary>Copia de los paquetes cargados en orden de carga. Tiempo O(p), espacio O(p).</summary>
        public Package[] GetLoad() => load.ToArray();

        private string LoadSubject => $"carga del vehículo {Plate}";

        private void EnsureCanLoad(Package package)
        {
            EnsureIsAvailable(package);
            if (package.RequiresColdChain && !IsRefrigerated)
            {
                throw new DomainValidationException(
                    LoadSubject, "el paquete requiere cadena de frío y el vehículo no es refrigerado");
            }

            if (package.WeightKg > AvailableCapacityKg)
            {
                throw new CapacityExceededException(Plate, package.WeightKg, AvailableCapacityKg);
            }
        }

        // RN-03 y RN-09: el paquete no puede estar ya cargado y el vehículo debe estar disponible.
        private void EnsureIsAvailable(Package package)
        {
            if (load.Contains(package))
            {
                throw new DomainValidationException(
                    LoadSubject, $"el paquete {package.TrackingNumber} ya está cargado");
            }

            if (Status == VehicleStatus.InRoute)
            {
                throw new DomainValidationException(LoadSubject, "el vehículo está en ruta con otro pedido");
            }
        }
    }
}
