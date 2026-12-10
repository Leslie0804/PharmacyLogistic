using PharmacyLogistics.Algorithms;
using PharmacyLogistics.DataStructures;
using PharmacyLogistics.Tests.DataStructures;
using static PharmacyLogistics.Algorithms.ShortestPathTraceAction;

namespace PharmacyLogistics.Tests.Algorithms
{
    public class DijkstraShortestPathFinderTests
    {
        private static DijkstraShortestPathFinder<string> CreateFinder() => new(new PolynomialStringHash());

        private static DijkstraShortestPathFinder<string> ComputeFromA()
        {
            var finder = CreateFinder();
            finder.Compute(GraphTestFactory.CreateVerificationGraph(), "A");
            return finder;
        }

        [Fact]
        public void VerificationValues_DistancesFromA()
        {
            var finder = ComputeFromA();

            Assert.Equal(0, finder.GetDistance("A"));
            Assert.Equal(3, finder.GetDistance("B"));
            Assert.Equal(2, finder.GetDistance("C"));
            Assert.Equal(8, finder.GetDistance("D"));
            Assert.Equal(10, finder.GetDistance("E"));
        }

        [Fact]
        public void VerificationValues_PathsReconstructedRecursively()
        {
            var finder = ComputeFromA();

            Assert.Equal(new[] { "A" }, finder.GetPath("A"));
            Assert.Equal(new[] { "A", "C", "B" }, finder.GetPath("B"));
            Assert.Equal(new[] { "A", "C", "B", "D" }, finder.GetPath("D"));
            Assert.Equal(new[] { "A", "C", "B", "D", "E" }, finder.GetPath("E"));
        }

        [Fact]
        public void VerificationValues_IsolatedF_IsUnreachableWithExplicitResult()
        {
            var finder = ComputeFromA();

            Assert.False(finder.IsReachable("F"));
            Assert.False(finder.TryGetPath("F", out string[]? path));
            Assert.Null(path);
            var onDistance = Assert.Throws<ItemNotFoundException>(() => finder.GetDistance("F"));
            Assert.Throws<ItemNotFoundException>(() => finder.GetPath("F"));
            Assert.Contains("'F'", onDistance.Message);
            Assert.Contains("inalcanzable", onDistance.Message);
            Assert.True(finder.IsReachable("E"));
        }

        [Fact]
        public void DisconnectedGraph_OnlyTheSourceComponentIsReachable()
        {
            var graph = GraphTestFactory.CreateWithVertices("A", "B", "X", "Y");
            graph.AddEdge("A", "B", 3);
            graph.AddEdge("X", "Y", 7);
            var finder = CreateFinder();

            finder.Compute(graph, "A");
            Assert.True(finder.IsReachable("B"));
            Assert.False(finder.IsReachable("X"));
            Assert.False(finder.IsReachable("Y"));

            finder.Compute(graph, "X");
            Assert.Equal(new[] { "X", "Y" }, finder.GetPath("Y"));
            Assert.False(finder.IsReachable("A"));
        }

        [Fact]
        public void TargetNotInGraph_IsReportedAsUnreachable()
        {
            var finder = ComputeFromA();

            Assert.False(finder.IsReachable("Z"));
            Assert.False(finder.TryGetPath("Z", out _));
        }

        [Fact]
        public void VerificationTrace_ActionsAndHeapSizesInOrder()
        {
            ShortestPathTraceStep<string>[] trace = ComputeFromA().GetTrace();

            ShortestPathTraceAction[] expectedActions =
            [
                Settle, Improve, Improve,
                Settle, SkipSettled, Improve, Improve, Improve,
                Settle, SkipSettled, SkipSettled, Improve,
                DiscardStale,
                Settle, SkipSettled, SkipSettled, Improve,
                DiscardStale,
                Settle, SkipSettled, SkipSettled,
                DiscardStale
            ];
            int[] expectedHeapSizes = [0, 1, 2, 1, 1, 2, 3, 4, 3, 3, 3, 4, 3, 2, 2, 2, 3, 2, 1, 1, 1, 0];
            Assert.Equal(expectedActions, ActionsOf(trace));
            Assert.Equal(expectedHeapSizes, HeapSizesOf(trace));
            Assert.Equal(new[] { "A", "C", "B", "D", "E" }, SettledOrderOf(trace));
        }

        [Fact]
        public void VerificationTrace_RelaxationDetails()
        {
            ShortestPathTraceStep<string>[] trace = ComputeFromA().GetTrace();

            ShortestPathTraceStep<string> firstReachOfB = trace[1];
            Assert.Equal(("A", "B", 4.0), (firstReachOfB.Vertex, firstReachOfB.Neighbor, firstReachOfB.EdgeWeight));
            Assert.Equal(double.PositiveInfinity, firstReachOfB.PreviousDistance);
            Assert.Equal(4, firstReachOfB.CandidateDistance);

            ShortestPathTraceStep<string> betterB = trace[5];
            Assert.Equal(("C", "B", 4.0, 3.0), (betterB.Vertex, betterB.Neighbor,
                betterB.PreviousDistance, betterB.CandidateDistance));

            ShortestPathTraceStep<string> staleB = trace[12];
            Assert.Equal(("B", 4.0), (staleB.Vertex, staleB.VertexDistance));
        }

        [Fact]
        public void VerificationTrace_StepNumbersAreConsecutiveFromOne()
        {
            int[] stepNumbers = StepNumbersOf(ComputeFromA().GetTrace());

            for (int index = 0; index < stepNumbers.Length; index++)
            {
                Assert.Equal(index + 1, stepNumbers[index]);
            }
        }

        [Fact]
        public void SettleStep_HasNoNeighbor()
        {
            ShortestPathTraceStep<string> settle = ComputeFromA().GetTrace()[0];

            Assert.False(settle.IsRelaxation);
            Assert.False(settle.TryGetNeighbor(out _));
            Assert.Throws<InvalidOperationException>(() => settle.Neighbor);
            Assert.True(double.IsNaN(settle.EdgeWeight));
        }

        [Fact]
        public void Queries_BeforeCompute_ThrowInvalidOperationException()
        {
            var finder = CreateFinder();

            Assert.Throws<InvalidOperationException>(() => finder.IsReachable("A"));
            Assert.Throws<InvalidOperationException>(() => finder.GetDistance("A"));
            Assert.Throws<InvalidOperationException>(() => finder.GetPath("A"));
            Assert.Throws<InvalidOperationException>(() => finder.TryGetPath("A", out _));
            Assert.Throws<InvalidOperationException>(() => finder.GetTrace());
        }

        [Fact]
        public void Compute_SourceNotInGraph_ThrowsAndKeepsPreviousResult()
        {
            var finder = ComputeFromA();

            var exception = Assert.Throws<ItemNotFoundException>(
                () => finder.Compute(GraphTestFactory.CreateVerificationGraph(), "Z"));

            Assert.Contains("'Z'", exception.Message);
            Assert.Equal(10, finder.GetDistance("E"));
        }

        [Fact]
        public void NullArguments_ThrowArgumentNullException()
        {
            var finder = ComputeFromA();

            Assert.Throws<ArgumentNullException>(() => new DijkstraShortestPathFinder<string>(null!));
            Assert.Throws<ArgumentNullException>(() => finder.Compute(null!, "A"));
            Assert.Throws<ArgumentNullException>(
                () => finder.Compute(GraphTestFactory.CreateVerificationGraph(), null!));
            Assert.Throws<ArgumentNullException>(() => finder.IsReachable(null!));
        }

        [Fact]
        public void Recompute_FromAnotherSource_ReplacesResultAndTrace()
        {
            var finder = ComputeFromA();

            finder.Compute(GraphTestFactory.CreateVerificationGraph(), "E");

            Assert.Equal(10, finder.GetDistance("A"));
            Assert.Equal(new[] { "E", "D", "B", "C", "A" }, finder.GetPath("A"));
            ShortestPathTraceStep<string> first = finder.GetTrace()[0];
            Assert.Equal((Settle, "E", 1), (first.Action, first.Vertex, first.StepNumber));
        }

        [Fact]
        public void LongChain_FiveThousandVertices_RecursivePathDoesNotOverflow()
        {
            const int length = 5_000;
            var finder = CreateFinder();

            finder.Compute(CreateChain(length), "V0");
            string[] path = finder.GetPath($"V{length - 1}");

            Assert.Equal(length, path.Length);
            Assert.Equal(("V0", "V4999"), (path[0], path[^1]));
            Assert.Equal(length - 1, finder.GetDistance("V4999"));
        }

        [Fact]
        public void RandomGraph_MatchesReferenceAndEveryPathIsConsistent()
        {
            const int vertexCount = 200;
            double[,] weights = CreateRandomWeights(vertexCount, new Random(2026));
            var reference = new ReferenceCase(weights, ReferenceShortestPaths.Distances(weights, 0));
            var finder = CreateFinder();

            finder.Compute(CreateGraph(weights), "V0");

            for (int target = 0; target < vertexCount; target++)
            {
                AssertMatchesReference(finder, reference, target);
            }
        }

        // Pesos de la matriz de referencia y las distancias que calculó el Dijkstra de referencia O(V²).
        private sealed record ReferenceCase(double[,] Weights, double[] Distances);

        private static void AssertMatchesReference(
            DijkstraShortestPathFinder<string> finder, ReferenceCase reference, int target)
        {
            string name = $"V{target}";
            double expected = reference.Distances[target];
            Assert.Equal(!double.IsPositiveInfinity(expected), finder.IsReachable(name));
            if (!finder.TryGetPath(name, out string[]? path))
            {
                return;
            }

            Assert.Equal(expected, finder.GetDistance(name));
            Assert.Equal(expected, SumOfPathWeights(reference.Weights, path));
        }

        // Suma los pesos de la matriz a lo largo del camino; falla si el camino usa una arista inexistente.
        private static double SumOfPathWeights(double[,] weights, string[] path)
        {
            double total = 0;
            for (int index = 1; index < path.Length; index++)
            {
                double weight = weights[int.Parse(path[index - 1][1..]), int.Parse(path[index][1..])];
                Assert.True(weight > 0, $"El camino a {path[^1]} usa una arista que no existe.");
                total += weight;
            }

            return total;
        }

        // Cadena V0 – V1 – … – V(length-1) con pesos 1: el camino más largo posible para la reconstrucción recursiva.
        private static AdjacencyListGraph<string> CreateChain(int length)
        {
            var graph = GraphTestFactory.CreateWithVertices("V0");
            for (int index = 1; index < length; index++)
            {
                graph.AddVertex($"V{index}");
                graph.AddEdge($"V{index - 1}", $"V{index}", 1);
            }

            return graph;
        }

        // Hasta 600 aristas aleatorias con pesos de 1 a 20 (0 en la matriz = sin arista); puede quedar no conexo.
        private static double[,] CreateRandomWeights(int vertexCount, Random random)
        {
            var weights = new double[vertexCount, vertexCount];
            for (int edge = 0; edge < 600; edge++)
            {
                int first = random.Next(vertexCount);
                int second = random.Next(vertexCount);
                if (first != second && weights[first, second] == 0)
                {
                    weights[first, second] = weights[second, first] = random.Next(1, 21);
                }
            }

            return weights;
        }

        private static AdjacencyListGraph<string> CreateGraph(double[,] weights)
        {
            int count = weights.GetLength(0);
            var graph = GraphTestFactory.CreateWithVertices();
            for (int index = 0; index < count; index++)
            {
                graph.AddVertex($"V{index}");
            }

            for (int first = 0; first < count; first++)
            {
                AddEdgesFrom(graph, weights, first);
            }

            return graph;
        }

        // Cada arista se agrega una sola vez (second > first), porque el grafo es no dirigido.
        private static void AddEdgesFrom(AdjacencyListGraph<string> graph, double[,] weights, int first)
        {
            for (int second = first + 1; second < weights.GetLength(0); second++)
            {
                if (weights[first, second] > 0)
                {
                    graph.AddEdge($"V{first}", $"V{second}", weights[first, second]);
                }
            }
        }

        private static ShortestPathTraceAction[] ActionsOf(ShortestPathTraceStep<string>[] trace) =>
            Project(trace, step => step.Action);

        private static int[] HeapSizesOf(ShortestPathTraceStep<string>[] trace) =>
            Project(trace, step => step.HeapSize);

        private static int[] StepNumbersOf(ShortestPathTraceStep<string>[] trace) =>
            Project(trace, step => step.StepNumber);

        private static TResult[] Project<TResult>(
            ShortestPathTraceStep<string>[] trace, Func<ShortestPathTraceStep<string>, TResult> selector)
        {
            var values = new TResult[trace.Length];
            for (int index = 0; index < trace.Length; index++)
            {
                values[index] = selector(trace[index]);
            }

            return values;
        }

        private static string[] SettledOrderOf(ShortestPathTraceStep<string>[] trace)
        {
            var settled = new string[5];
            int count = 0;
            foreach (ShortestPathTraceStep<string> step in trace)
            {
                if (step.Action == Settle)
                {
                    settled[count++] = step.Vertex;
                }
            }

            Assert.Equal(settled.Length, count);
            return settled;
        }
    }
}
