using PharmacyLogistics.Domain;

namespace PharmacyLogistics.Services
{
    /// <summary>Un renglón de la hoja de ruta del transportista: un tramo y lo acumulado hasta su final.</summary>
    public sealed class RouteLeg
    {
        /// <summary>Número del tramo dentro de la ruta, empezando en 1.</summary>
        public required int Number { get; init; }

        public required DistributionNode From { get; init; }

        public required DistributionNode To { get; init; }

        /// <summary>Kilómetros de este tramo.</summary>
        public required double DistanceKm { get; init; }

        /// <summary>Kilómetros desde el origen hasta el final de este tramo.</summary>
        public required double CumulativeKm { get; init; }

        /// <summary>
        /// Minutos estimados desde el origen hasta el final del tramo, con la velocidad promedio
        /// <see cref="RoutingService.AverageSpeedKmPerHour"/> ([SUPUESTO] documentado).
        /// </summary>
        public double CumulativeMinutes => RoutingService.ToMinutes(CumulativeKm);
    }
}
