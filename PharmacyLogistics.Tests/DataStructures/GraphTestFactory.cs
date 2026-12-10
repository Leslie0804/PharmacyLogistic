using PharmacyLogistics.DataStructures;

namespace PharmacyLogistics.Tests.DataStructures
{
    /// <summary>Grafos pequeños para las pruebas (sección 7 de las instrucciones), sin datos del escenario.</summary>
    internal static class GraphTestFactory
    {
        /// <summary>
        /// Grafo de verificación: A–B 4, A–C 2, B–C 1, B–D 5, C–D 8, C–E 10, D–E 2, más el nodo F sin aristas.
        /// </summary>
        public static AdjacencyListGraph<string> CreateVerificationGraph()
        {
            var graph = CreateWithVertices("A", "B", "C", "D", "E", "F");
            graph.AddEdge("A", "B", 4);
            graph.AddEdge("A", "C", 2);
            graph.AddEdge("B", "C", 1);
            graph.AddEdge("B", "D", 5);
            graph.AddEdge("C", "D", 8);
            graph.AddEdge("C", "E", 10);
            graph.AddEdge("D", "E", 2);
            return graph;
        }

        public static AdjacencyListGraph<string> CreateWithVertices(params string[] vertices)
        {
            var graph = new AdjacencyListGraph<string>(new PolynomialStringHash());
            foreach (string vertex in vertices)
            {
                graph.AddVertex(vertex);
            }

            return graph;
        }
    }
}
