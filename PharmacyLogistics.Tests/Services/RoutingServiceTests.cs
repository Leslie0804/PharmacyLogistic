using PharmacyLogistics.Algorithms;
using PharmacyLogistics.Domain;
using PharmacyLogistics.Services;
using PharmacyLogistics.Tests.Algorithms;

namespace PharmacyLogistics.Tests.Services
{
    public class RoutingServiceTests
    {
        private const string Factory = "FAB-01";
        private const string Pharmacy = "FAR-12";
        private const int DistancePrecision = 9;
        private static readonly SampleScenario Scenario = new SampleScenarioGenerator().Generate();

        // Cada prueba usa un servicio nuevo, porque cerrar tramos cambia su estado.
        private static RoutingService CreateService() => new(Scenario);

        [Fact]
        public void Constructor_IndexesWholeNetworkWithNoClosures()
        {
            var service = CreateService();

            Assert.Equal(Scenario.NodeCount, service.NodeCount);
            Assert.Equal(Scenario.EdgeCount, service.RoadCount);
            Assert.Equal(0, service.ClosedRoadCount);
            Assert.Empty(service.GetClosedRoads());
            Assert.Equal("ALM-03", service.GetNode("  alm-03 ").Id);
        }

        [Fact]
        public void PlanRoute_FromWarehouse_MatchesIndependentReferenceForEveryNode()
        {
            var service = CreateService();
            DistributionNode[] nodes = Scenario.Nodes;
            double[] expected = ReferenceShortestPaths.Distances(BuildWeights(nodes, Scenario.Edges), 0);

            for (int index = 0; index < nodes.Length; index++)
            {
                RoutePlan plan = service.PlanRoute(Factory, nodes[index].Id);
                Assert.True(plan.IsReachable, $"{nodes[index].Id} debería ser alcanzable.");
                Assert.Equal(expected[index], plan.TotalKm, DistancePrecision);
            }
        }

        [Fact]
        public void PlanRoute_RouteSheetIsConsistent()
        {
            RoutePlan plan = CreateService().PlanRoute(Factory, Pharmacy);
            DistributionNode[] nodes = plan.GetNodes();
            RouteLeg[] legs = plan.GetLegs();

            Assert.Equal((Factory, Pharmacy), (plan.Origin.Id, plan.Destination.Id));
            Assert.Equal((Factory, Pharmacy), (nodes[0].Id, nodes[^1].Id));
            Assert.Equal(nodes.Length - 1, legs.Length);
            double totalKm = AssertLegsFollowTheNodes(legs, nodes);
            Assert.Equal(totalKm, plan.TotalKm, DistancePrecision);
            Assert.Equal(plan.TotalKm * 60 / RoutingService.AverageSpeedKmPerHour, plan.EstimatedMinutes, 9);
            Assert.NotEmpty(plan.GetTrace());
        }

        // Cada tramo une dos nodos consecutivos del camino, con su distancia real y acumulados correctos.
        // Devuelve la suma de las distancias de los tramos.
        private static double AssertLegsFollowTheNodes(RouteLeg[] legs, DistributionNode[] nodes)
        {
            double runningKm = 0;
            for (int index = 0; index < legs.Length; index++)
            {
                RouteLeg leg = legs[index];
                runningKm += leg.DistanceKm;
                Assert.Equal((index + 1, nodes[index].Id, nodes[index + 1].Id), (leg.Number, leg.From.Id, leg.To.Id));
                Assert.Equal(FindRoadKm(leg.From.Id, leg.To.Id), leg.DistanceKm);
                Assert.Equal(runningKm, leg.CumulativeKm, DistancePrecision);
                Assert.Equal(leg.CumulativeKm * 2, leg.CumulativeMinutes, DistancePrecision);
            }

            return runningKm;
        }

        [Fact]
        public void PlanRoute_SameOriginAndDestination_IsSingleNodeWithZeroKm()
        {
            RoutePlan plan = CreateService().PlanRoute(Pharmacy, Pharmacy);

            Assert.True(plan.IsReachable);
            Assert.Equal(Pharmacy, Assert.Single(plan.GetNodes()).Id);
            Assert.Empty(plan.GetLegs());
            Assert.Equal(0, plan.TotalKm);
            Assert.Equal(0, plan.EstimatedMinutes);
        }

        [Fact]
        public void PlanRoute_IsUndirected_SameDistanceInBothDirections()
        {
            var service = CreateService();

            RoutePlan forward = service.PlanRoute(Factory, Pharmacy);
            RoutePlan backward = service.PlanRoute(Pharmacy, Factory);

            Assert.Equal(forward.TotalKm, backward.TotalKm, DistancePrecision);
            Assert.Equal(forward.GetNodes().Length, backward.GetNodes().Length);
        }

        [Fact]
        public void CloseAllRoadsOfAddress_GivesExplicitUnreachablePlan_ThenReopenRestoresIt()
        {
            var service = CreateService();
            int closed = CloseEveryRoadOf(service, Pharmacy);

            RoutePlan plan = service.PlanRoute(Factory, Pharmacy);

            Assert.True(closed > 0);
            Assert.False(plan.IsReachable);
            Assert.Empty(plan.GetNodes());
            Assert.Empty(plan.GetLegs());
            Assert.NotEmpty(plan.GetTrace());
            var exception = Assert.Throws<RouteException>(() => plan.TotalKm);
            Assert.Contains("no hay ruta disponible", exception.Message);
            Assert.False(service.PlanRoute(Pharmacy, Factory).IsReachable);
            Assert.Equal(closed, service.ReopenAllRoads());
            Assert.True(service.PlanRoute(Factory, Pharmacy).IsReachable);
            Assert.Equal(0, service.ClosedRoadCount);
        }

        [Fact]
        public void CloseRoad_IsClosedInBothDirections()
        {
            var service = CreateService();
            RoadEdge road = Scenario.Edges[0];

            service.CloseRoad(road.From.Id, road.To.Id);

            Assert.True(service.IsRoadClosed(road.From.Id, road.To.Id));
            Assert.True(service.IsRoadClosed(road.To.Id, road.From.Id));
            var exception = Assert.Throws<RouteException>(() => service.CloseRoad(road.To.Id, road.From.Id));
            Assert.Contains("ya está cerrado", exception.Message);
            Assert.Same(road, Assert.Single(service.GetClosedRoads()));
            service.ReopenRoad(road.To.Id, road.From.Id);
            Assert.False(service.IsRoadClosed(road.From.Id, road.To.Id));
        }

        [Fact]
        public void CloseRoadOnRoute_NewRouteAvoidsItInBothDirectionsAndIsNotShorter()
        {
            var service = CreateService();
            RoutePlan original = service.PlanRoute(Factory, Pharmacy);
            RouteLeg firstLeg = original.GetLegs()[0];

            service.CloseRoad(firstLeg.To.Id, firstLeg.From.Id);
            RoutePlan detour = service.PlanRoute(Factory, Pharmacy);
            RoutePlan backward = service.PlanRoute(Pharmacy, Factory);

            Assert.True(detour.IsReachable);
            Assert.True(detour.TotalKm >= original.TotalKm);
            AssertDoesNotUse(detour, firstLeg.From.Id, firstLeg.To.Id);
            AssertDoesNotUse(backward, firstLeg.From.Id, firstLeg.To.Id);
        }

        [Fact]
        public void UnknownNodesAndRoads_ThrowRouteExceptionWithContext()
        {
            var service = CreateService();
            RoadEdge road = Scenario.Edges[0];

            var unknownNode = Assert.Throws<RouteException>(() => service.PlanRoute(Factory, "FAR-99"));
            var notAdjacent = Assert.Throws<RouteException>(() => service.CloseRoad(Factory, Pharmacy));
            var notClosed = Assert.Throws<RouteException>(() => service.ReopenRoad(road.From.Id, road.To.Id));

            Assert.Contains("'FAR-99'", unknownNode.Message);
            Assert.Contains("no existe un tramo directo", notAdjacent.Message);
            Assert.Contains("no está cerrado", notClosed.Message);
            Assert.Equal(0, service.ClosedRoadCount);
        }

        [Fact]
        public void NullArguments_ThrowArgumentNullException()
        {
            var service = CreateService();

            Assert.Throws<ArgumentNullException>(() => new RoutingService(null!));
            Assert.Throws<ArgumentNullException>(() => service.PlanRoute(null!, Pharmacy));
            Assert.Throws<ArgumentNullException>(() => service.CloseRoad(Factory, null!));
            Assert.Throws<ArgumentNullException>(() => service.GetNode(null!));
        }

        // Auditoría de la Fase 7: las fábricas de RoutePlan validan sus datos en lugar de fallar con
        // NullReferenceException o aceptar nulos en silencio.
        [Fact]
        public void RoutePlanFactories_RejectNullOrEmptyData()
        {
            DistributionNode node = Scenario.Nodes[0];

            Assert.Throws<ArgumentNullException>(() => RoutePlan.Reachable(null!, [], []));
            Assert.Throws<ArgumentNullException>(() => RoutePlan.Reachable([node], null!, []));
            Assert.Throws<ArgumentNullException>(() => RoutePlan.Reachable([node], [], null!));
            Assert.Throws<ArgumentException>(() => RoutePlan.Reachable([], [], []));
            Assert.Throws<ArgumentNullException>(() => RoutePlan.Unreachable(null!, node, []));
            Assert.Throws<ArgumentNullException>(() => RoutePlan.Unreachable(node, null!, []));
            Assert.Throws<ArgumentNullException>(() => RoutePlan.Unreachable(node, node, null!));
        }

        [Fact]
        public void Trace_StartsAtOriginAndSettlesEveryReachableNode()
        {
            ShortestPathTraceStep<string>[] trace = CreateService().PlanRoute(Factory, Pharmacy).GetTrace();

            int settled = 0;
            foreach (ShortestPathTraceStep<string> step in trace)
            {
                settled += step.Action == ShortestPathTraceAction.Settle ? 1 : 0;
            }

            Assert.Equal((ShortestPathTraceAction.Settle, Factory, 0.0),
                (trace[0].Action, trace[0].Vertex, trace[0].VertexDistance));
            Assert.Equal(Scenario.NodeCount, settled);
        }

        private static int CloseEveryRoadOf(RoutingService service, string nodeId)
        {
            int closed = 0;
            foreach (RoadEdge road in service.GetRoads())
            {
                if (road.From.Id == nodeId || road.To.Id == nodeId)
                {
                    service.CloseRoad(road.From.Id, road.To.Id);
                    closed++;
                }
            }

            return closed;
        }

        private static void AssertDoesNotUse(RoutePlan plan, string firstId, string secondId)
        {
            foreach (RouteLeg leg in plan.GetLegs())
            {
                bool usesRoad = (leg.From.Id == firstId && leg.To.Id == secondId)
                                || (leg.From.Id == secondId && leg.To.Id == firstId);
                Assert.False(usesRoad, $"La ruta usa el tramo cerrado {firstId} – {secondId}.");
            }
        }

        private static double FindRoadKm(string firstId, string secondId)
        {
            foreach (RoadEdge road in Scenario.Edges)
            {
                if ((road.From.Id == firstId && road.To.Id == secondId)
                    || (road.From.Id == secondId && road.To.Id == firstId))
                {
                    return road.DistanceKm;
                }
            }

            throw new InvalidOperationException($"La prueba no encontró el tramo {firstId} – {secondId}.");
        }

        private static double[,] BuildWeights(DistributionNode[] nodes, RoadEdge[] edges)
        {
            var weights = new double[nodes.Length, nodes.Length];
            foreach (RoadEdge edge in edges)
            {
                int from = Array.IndexOf(nodes, edge.From);
                int to = Array.IndexOf(nodes, edge.To);
                weights[from, to] = weights[to, from] = edge.DistanceKm;
            }

            return weights;
        }
    }
}
