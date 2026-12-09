using PharmacyLogistics.Domain;

namespace PharmacyLogistics.Services
{
    /// <summary>Genera la flota de ejemplo: 5 vehículos estándar y 3 refrigerados, con capacidad en kg.</summary>
    public sealed class FleetGenerator
    {
        public const int StandardVehicleCount = 5;
        public const int RefrigeratedVehicleCount = 3;

        private readonly Random random;

        /// <summary>Crea el generador con la fuente aleatoria del escenario (semilla fija). Tiempo O(1).</summary>
        /// <exception cref="ArgumentNullException">Si la fuente aleatoria es nula.</exception>
        public FleetGenerator(Random random)
        {
            this.random = random ?? throw new ArgumentNullException(
                nameof(random), "El generador de la flota necesita una fuente de números aleatorios.");
        }

        /// <summary>
        /// Crea la flota. [SUPUESTO] Estándar: 500 a 1,500 kg; refrigerados: 300 a 800 kg, en múltiplos de 50.
        /// Tiempo O(f), espacio O(f), f = vehículos.
        /// </summary>
        public Vehicle[] CreateFleet()
        {
            var fleet = new Vehicle[StandardVehicleCount + RefrigeratedVehicleCount];
            for (int index = 0; index < StandardVehicleCount; index++)
            {
                fleet[index] = Vehicle.CreateStandard(CreatePlate(index), 500 + 50 * random.Next(0, 21));
            }

            for (int index = StandardVehicleCount; index < fleet.Length; index++)
            {
                fleet[index] = Vehicle.CreateRefrigerated(CreatePlate(index), 300 + 50 * random.Next(0, 11));
            }

            return fleet;
        }

        private static string CreatePlate(int index) => $"PHL-{101 + index}";
    }
}
