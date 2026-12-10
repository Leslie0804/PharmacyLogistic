namespace PharmacyLogistics.Algorithms
{
    /// <summary>Qué hizo Dijkstra en un paso de la traza.</summary>
    public enum ShortestPathTraceAction
    {
        /// <summary>Se extrajo del heap la menor distancia y el vértice quedó con su distancia definitiva.</summary>
        Settle,

        /// <summary>Relajación: el camino por el vértice actual mejora la distancia del vecino.</summary>
        Improve,

        /// <summary>Relajación: pasar por el vértice actual no mejora la distancia que ya tenía el vecino.</summary>
        KeepCurrent,

        /// <summary>Relajación omitida: el vecino ya tiene su distancia definitiva.</summary>
        SkipSettled,

        /// <summary>Se extrajo del heap una entrada vieja de un vértice que ya era definitivo y se descartó.</summary>
        DiscardStale
    }
}
