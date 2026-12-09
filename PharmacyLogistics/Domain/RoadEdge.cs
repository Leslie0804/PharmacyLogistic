namespace PharmacyLogistics.Domain
{
    /// <summary>Tramo vial no dirigido entre dos nodos de la red, con su distancia en kilómetros.</summary>
    public sealed class RoadEdge
    {
        /// <summary>Crea un tramo vial entre dos nodos distintos. Tiempo O(1), espacio O(1).</summary>
        /// <exception cref="DomainValidationException">
        /// Si falta un nodo, son el mismo o la distancia no es positiva.
        /// </exception>
        public RoadEdge(DistributionNode from, DistributionNode to, double distanceKm)
        {
            From = DomainRules.RequireNotNull(from, "nodo de origen del tramo");
            To = DomainRules.RequireNotNull(to, "nodo de destino del tramo");
            if (from.Id == to.Id)
            {
                throw new DomainValidationException("tramo vial", $"no puede unir el nodo {from.Id} consigo mismo");
            }

            DistanceKm = DomainRules.RequirePositive(distanceKm, "distancia del tramo");
        }

        public DistributionNode From { get; }

        public DistributionNode To { get; }

        public double DistanceKm { get; }
    }
}
