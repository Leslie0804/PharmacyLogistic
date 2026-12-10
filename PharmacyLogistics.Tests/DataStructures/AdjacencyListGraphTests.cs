using PharmacyLogistics.DataStructures;

namespace PharmacyLogistics.Tests.DataStructures
{
    public class AdjacencyListGraphTests
    {
        private static AdjacencyListGraph<string> CreateGraph(params string[] vertices) =>
            GraphTestFactory.CreateWithVertices(vertices);

        [Fact]
        public void AddEdge_IsUndirected_StoredInBothListsAndCountedOnce()
        {
            var graph = CreateGraph("A", "B");

            graph.AddEdge("A", "B", 4);

            Assert.Equal(1, graph.EdgeCount);
            WeightedNeighbor<string> fromA = Assert.Single(graph.GetNeighbors("A"));
            WeightedNeighbor<string> fromB = Assert.Single(graph.GetNeighbors("B"));
            Assert.Equal(("B", 4.0), (fromA.Vertex, fromA.Weight));
            Assert.Equal(("A", 4.0), (fromB.Vertex, fromB.Weight));
        }

        [Fact]
        public void VerificationGraph_CountsAndNeighborsInInsertionOrder()
        {
            var graph = GraphTestFactory.CreateVerificationGraph();

            Assert.Equal(6, graph.VertexCount);
            Assert.Equal(7, graph.EdgeCount);
            WeightedNeighbor<string>[] neighbors = graph.GetNeighbors("C");
            Assert.Equal(new[] { "A", "B", "D", "E" }, VerticesOf(neighbors));
            Assert.Equal(new[] { 2.0, 1.0, 8.0, 10.0 }, WeightsOf(neighbors));
            Assert.Empty(graph.GetNeighbors("F"));
        }

        [Fact]
        public void GetVertices_ReturnsCopyInInsertionOrder()
        {
            var graph = CreateGraph("A", "B", "C");

            string[] vertices = graph.GetVertices();
            vertices[0] = "Z";

            Assert.Equal(new[] { "A", "B", "C" }, graph.GetVertices());
            Assert.True(graph.ContainsVertex("B"));
            Assert.False(graph.ContainsVertex("Z"));
        }

        [Fact]
        public void AddVertex_Duplicate_ThrowsDuplicateKeyException()
        {
            var graph = CreateGraph("A");

            var exception = Assert.Throws<DuplicateKeyException>(() => graph.AddVertex("A"));

            Assert.Contains("grafo", exception.Message);
            Assert.Equal(1, graph.VertexCount);
        }

        [Fact]
        public void AddEdge_DuplicateInEitherDirection_ThrowsAndKeepsCount()
        {
            var graph = CreateGraph("A", "B");
            graph.AddEdge("A", "B", 4);

            Assert.Throws<DuplicateKeyException>(() => graph.AddEdge("A", "B", 7));
            Assert.Throws<DuplicateKeyException>(() => graph.AddEdge("B", "A", 7));
            Assert.Equal(1, graph.EdgeCount);
            Assert.Single(graph.GetNeighbors("B"));
        }

        [Fact]
        public void AddEdge_SelfLoop_ThrowsArgumentException()
        {
            var graph = CreateGraph("A");

            var exception = Assert.Throws<ArgumentException>(() => graph.AddEdge("A", "A", 1));

            Assert.Contains("consigo mismo", exception.Message);
            Assert.Equal(0, graph.EdgeCount);
        }

        [Theory]
        [InlineData(0.0)]
        [InlineData(-1.0)]
        [InlineData(double.NaN)]
        [InlineData(double.PositiveInfinity)]
        public void AddEdge_InvalidWeight_ThrowsArgumentOutOfRange(double weight)
        {
            var graph = CreateGraph("A", "B");

            Assert.Throws<ArgumentOutOfRangeException>(() => graph.AddEdge("A", "B", weight));
            Assert.Equal(0, graph.EdgeCount);
        }

        [Fact]
        public void MissingVertex_ThrowsItemNotFoundExceptionNamingIt()
        {
            var graph = CreateGraph("A");

            var onEdge = Assert.Throws<ItemNotFoundException>(() => graph.AddEdge("A", "X", 1));
            var onNeighbors = Assert.Throws<ItemNotFoundException>(() => graph.GetNeighbors("Y"));

            Assert.Contains("'X'", onEdge.Message);
            Assert.Contains("'Y'", onNeighbors.Message);
        }

        [Fact]
        public void NullArguments_ThrowArgumentNullException()
        {
            var graph = CreateGraph("A");

            Assert.Throws<ArgumentNullException>(() => new AdjacencyListGraph<string>(null!));
            Assert.Throws<ArgumentNullException>(() => graph.AddVertex(null!));
            Assert.Throws<ArgumentNullException>(() => graph.AddEdge("A", null!, 1));
            Assert.Throws<ArgumentNullException>(() => graph.ContainsVertex(null!));
            Assert.Throws<ArgumentNullException>(() => graph.GetNeighbors(null!));
        }

        [Fact]
        public void ThousandVertices_GrowsAndKeepsEveryList()
        {
            var graph = CreateGraph();
            for (int index = 0; index < 1_000; index++)
            {
                graph.AddVertex($"V{index}");
                if (index > 0)
                {
                    graph.AddEdge($"V{index - 1}", $"V{index}", index);
                }
            }

            Assert.Equal(1_000, graph.VertexCount);
            Assert.Equal(999, graph.EdgeCount);
            Assert.Equal(new[] { "V499", "V501" }, VerticesOf(graph.GetNeighbors("V500")));
            Assert.Equal("V999", graph.GetVertices()[999]);
        }

        private static string[] VerticesOf(WeightedNeighbor<string>[] neighbors)
        {
            var vertices = new string[neighbors.Length];
            for (int index = 0; index < neighbors.Length; index++)
            {
                vertices[index] = neighbors[index].Vertex;
            }

            return vertices;
        }

        private static double[] WeightsOf(WeightedNeighbor<string>[] neighbors)
        {
            var weights = new double[neighbors.Length];
            for (int index = 0; index < neighbors.Length; index++)
            {
                weights[index] = neighbors[index].Weight;
            }

            return weights;
        }
    }
}
