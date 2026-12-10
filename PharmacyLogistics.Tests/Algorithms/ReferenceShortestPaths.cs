namespace PharmacyLogistics.Tests.Algorithms
{
    /// <summary>
    /// Dijkstra de referencia O(V²) sobre una matriz de pesos (0 = sin arista), independiente del código de
    /// producción: sin heap y sin listas de adyacencia. Solo sirve para comparar resultados en las pruebas.
    /// </summary>
    internal static class ReferenceShortestPaths
    {
        public static double[] Distances(double[,] weights, int source)
        {
            int count = weights.GetLength(0);
            var distances = new double[count];
            Array.Fill(distances, double.PositiveInfinity);
            var settled = new bool[count];
            distances[source] = 0;
            // Cada vuelta fija el nodo pendiente más cercano; termina cuando ya no queda ninguno alcanzable.
            int nearest;
            while ((nearest = FindNearestPending(distances, settled)) >= 0)
            {
                settled[nearest] = true;
                RelaxNeighbors(weights, distances, nearest);
            }

            return distances;
        }

        private static void RelaxNeighbors(double[,] weights, double[] distances, int nearest)
        {
            for (int vertex = 0; vertex < distances.Length; vertex++)
            {
                if (weights[nearest, vertex] > 0)
                {
                    distances[vertex] = Math.Min(distances[vertex], distances[nearest] + weights[nearest, vertex]);
                }
            }
        }

        private static int FindNearestPending(double[] distances, bool[] settled)
        {
            int nearest = -1;
            for (int vertex = 0; vertex < distances.Length; vertex++)
            {
                bool isCloser = nearest < 0 || distances[vertex] < distances[nearest];
                if (!settled[vertex] && !double.IsPositiveInfinity(distances[vertex]) && isCloser)
                {
                    nearest = vertex;
                }
            }

            return nearest;
        }
    }
}
