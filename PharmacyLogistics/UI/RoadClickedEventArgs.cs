using PharmacyLogistics.Domain;

namespace PharmacyLogistics.UI
{
    /// <summary>Datos del clic sobre un tramo del mapa.</summary>
    public sealed class RoadClickedEventArgs : EventArgs
    {
        /// <summary>Datos del clic: el tramo. Tiempo O(1).</summary>
        /// <exception cref="ArgumentNullException">Si el tramo es nulo.</exception>
        public RoadClickedEventArgs(RoadEdge road)
        {
            Road = road ?? throw new ArgumentNullException(nameof(road), "El clic debe indicar el tramo.");
        }

        public RoadEdge Road { get; }
    }
}
