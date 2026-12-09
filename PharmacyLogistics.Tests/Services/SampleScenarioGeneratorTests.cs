using PharmacyLogistics.Domain;
using PharmacyLogistics.Services;

namespace PharmacyLogistics.Tests.Services
{
    public class SampleScenarioGeneratorTests
    {
        private static readonly SampleScenario Scenario = new SampleScenarioGenerator().Generate();

        [Fact]
        public void Generate_Twice_ProducesIdenticalScenario()
        {
            SampleScenario other = new SampleScenarioGenerator().Generate();

            Assert.Equal(DescribeNetwork(Scenario), DescribeNetwork(other));
            Assert.Equal(DescribeCatalog(Scenario), DescribeCatalog(other));
            Assert.Equal(DescribeOrders(Scenario), DescribeOrders(other));
        }

        // Auditoría de la Fase 7: los generadores validan sus arreglos de entrada.
        [Fact]
        public void Generators_NullArrays_ThrowArgumentNullException()
        {
            var orderGenerator = new PharmacyOrderGenerator(new Random(1));

            Assert.Throws<ArgumentNullException>(() => orderGenerator.CreateOrders(null!, Scenario.Medicines));
            Assert.Throws<ArgumentNullException>(() => orderGenerator.CreateOrders(Scenario.Pharmacies, null!));
            Assert.Throws<ArgumentNullException>(() => PharmacyOrderGenerator.CreatePackages(null!));
            Assert.Throws<ArgumentNullException>(() => new LogisticsNetworkGenerator(new Random(1)).CreateEdges(null!));
        }

        [Fact]
        public void Network_HasTwoFactoriesTenWarehousesAndTwentyFivePharmacies()
        {
            Assert.Equal(37, Scenario.NodeCount);
            Assert.Equal(2, Scenario.CountNodes(NodeType.Factory));
            Assert.Equal(10, Scenario.CountNodes(NodeType.Warehouse));
            Assert.Equal(25, Scenario.CountNodes(NodeType.Pharmacy));
            Assert.Equal(25, Scenario.Pharmacies.Length);
        }

        [Fact]
        public void Network_AllPostalCodesAreFromMonterrey()
        {
            foreach (DistributionNode node in Scenario.Nodes)
            {
                Assert.InRange(int.Parse(node.PostalCode), 64000, 64999);
            }
        }

        // Cinco zonas con cinco farmacias cada una; cada zona tiene su rango de códigos postales.
        [Theory]
        [InlineData(0, "Centro", 64000)]
        [InlineData(1, "Norte", 64200)]
        [InlineData(2, "Sur", 64600)]
        [InlineData(3, "Oriente", 64400)]
        [InlineData(4, "Poniente", 64800)]
        public void Network_EachZoneHasFivePharmaciesInItsPostalRange(int zone, string zoneName, int basePostalCode)
        {
            DistributionNode[] pharmacies = Scenario.Pharmacies;
            for (int position = 0; position < 5; position++)
            {
                DistributionNode pharmacy = pharmacies[zone * 5 + position];
                Assert.Equal($"FAR-{zone * 5 + position + 1:00}", pharmacy.Id);
                Assert.Equal($"Farmacia {zoneName} {position + 1}", pharmacy.Name);
                Assert.InRange(int.Parse(pharmacy.PostalCode), basePostalCode, basePostalCode + 199);
            }
        }

        // Jerarquía Fábrica → Almacén → Farmacia: cada fábrica surte a 5 almacenes y ninguna farmacia
        // se conecta directamente con una fábrica.
        [Fact]
        public void Network_FollowsFactoryWarehousePharmacyHierarchy()
        {
            int factoryToWarehouse = 0;
            foreach (RoadEdge edge in Scenario.Edges)
            {
                Assert.False(Connects(edge, NodeType.Factory, NodeType.Pharmacy));
                Assert.False(Connects(edge, NodeType.Factory, NodeType.Factory));
                factoryToWarehouse += Connects(edge, NodeType.Factory, NodeType.Warehouse) ? 1 : 0;
            }

            Assert.Equal(10, factoryToWarehouse);
            foreach (DistributionNode pharmacy in Scenario.Pharmacies)
            {
                Assert.Contains(Scenario.Edges, edge => edge.From == pharmacy && edge.To.NodeType == NodeType.Warehouse
                    || edge.To == pharmacy && edge.From.NodeType == NodeType.Warehouse);
            }
        }

        [Fact]
        public void Network_IsConnected()
        {
            DistributionNode[] nodes = Scenario.Nodes;
            int[] component = ConnectedComponents.Label(nodes, Scenario.Edges);

            for (int i = 1; i < nodes.Length; i++)
            {
                Assert.Equal(component[0], component[i]);
            }
        }

        [Fact]
        public void Network_EdgesArePositiveAndNotRepeated()
        {
            RoadEdge[] edges = Scenario.Edges;
            for (int i = 0; i < edges.Length; i++)
            {
                Assert.True(edges[i].DistanceKm > 0);
                for (int j = i + 1; j < edges.Length; j++)
                {
                    Assert.False(
                        SameEndpoints(edges[i], edges[j]), $"Tramo repetido: {edges[i].From.Id}-{edges[i].To.Id}");
                }
            }
        }

        [Fact]
        public void Catalog_Has55MedicinesOnePerGenericName()
        {
            Assert.Equal(55, Scenario.MedicineCount);
            Assert.Equal(35, Scenario.CountMedicines(StorageType.Ambient));
            Assert.Equal(15, Scenario.CountMedicines(StorageType.Refrigerated));
            Assert.Equal(5, Scenario.CountMedicines(StorageType.Controlled));
            Assert.All(Scenario.Medicines, medicine => Assert.DoesNotContain("caja con", medicine.GenericName));
        }

        [Fact]
        public void Catalog_CodesAndNamesAreUnique()
        {
            Medicine[] medicines = Scenario.Medicines;
            for (int i = 0; i < medicines.Length; i++)
            {
                for (int j = i + 1; j < medicines.Length; j++)
                {
                    Assert.NotEqual(medicines[i].Code, medicines[j].Code);
                    Assert.NotEqual(medicines[i].GenericName, medicines[j].GenericName);
                }
            }
        }

        [Fact]
        public void Catalog_BatchesExpireWithinRange_AndSomeAreAlreadyExpired()
        {
            DateOnly referenceDate = SampleScenarioGenerator.ReferenceDate;
            int expired = 0;
            foreach (Medicine medicine in Scenario.Medicines)
            {
                Assert.InRange(medicine.BatchCount, 1, 3);
                foreach (Batch batch in medicine.GetBatches())
                {
                    Assert.InRange(batch.ExpirationDate, referenceDate.AddDays(-90), referenceDate.AddDays(1095));
                    expired += batch.IsExpiredOn(referenceDate) ? 1 : 0;
                }
            }

            Assert.True(expired > 0, "El escenario debe incluir lotes caducados para demostrar FEFO.");
        }

        [Fact]
        public void Orders_HaveLinesAndPackagesHaveUniqueTrackingNumbers()
        {
            Package[] packages = Scenario.Packages;
            Assert.Equal(Scenario.OrderCount, packages.Length);
            for (int i = 0; i < packages.Length; i++)
            {
                Assert.InRange(packages[i].Order.LineCount, 1, 4);
                Assert.Equal(NodeType.Pharmacy, packages[i].Destination.NodeType);
                for (int j = i + 1; j < packages.Length; j++)
                {
                    Assert.NotEqual(packages[i].TrackingNumber, packages[j].TrackingNumber);
                }
            }
        }

        [Fact]
        public void Orders_ArePlacedByPharmaciesOfTheNetwork()
        {
            Assert.Equal(80, Scenario.OrderCount);
            foreach (Order order in Scenario.Orders)
            {
                Assert.Contains(Scenario.Pharmacies, pharmacy => ReferenceEquals(pharmacy, order.Pharmacy));
            }
        }

        [Fact]
        public void Fleet_HasRefrigeratedVehiclesForEveryColdChainPackage()
        {
            double largestRefrigeratedCapacity = 0;
            foreach (Vehicle vehicle in Scenario.Vehicles)
            {
                if (vehicle.IsRefrigerated)
                {
                    largestRefrigeratedCapacity = Math.Max(largestRefrigeratedCapacity, vehicle.CapacityKg);
                }
            }

            Assert.Equal(8, Scenario.VehicleCount);
            foreach (Package package in Scenario.Packages)
            {
                Assert.True(!package.RequiresColdChain || package.WeightKg <= largestRefrigeratedCapacity);
            }
        }

        private static bool Connects(RoadEdge edge, NodeType first, NodeType second)
        {
            return (edge.From.NodeType == first && edge.To.NodeType == second)
                || (edge.From.NodeType == second && edge.To.NodeType == first);
        }

        private static bool SameEndpoints(RoadEdge first, RoadEdge second)
        {
            return (first.From.Id == second.From.Id && first.To.Id == second.To.Id)
                || (first.From.Id == second.To.Id && first.To.Id == second.From.Id);
        }

        private static string DescribeNetwork(SampleScenario scenario)
        {
            var text = new System.Text.StringBuilder();
            foreach (DistributionNode node in scenario.Nodes)
            {
                text.Append($"{node.Id}|{node.PostalCode}|{node.X}|{node.Y};");
            }

            foreach (RoadEdge edge in scenario.Edges)
            {
                text.Append($"{edge.From.Id}-{edge.To.Id}:{edge.DistanceKm};");
            }

            return text.ToString();
        }

        private static string DescribeCatalog(SampleScenario scenario)
        {
            var text = new System.Text.StringBuilder();
            foreach (Medicine medicine in scenario.Medicines)
            {
                text.Append($"{medicine.Code}|{medicine.GenericName}|{medicine.WeightKg}|{medicine.Price}|");
                text.Append($"{medicine.TotalStock};");
            }

            return text.ToString();
        }

        private static string DescribeOrders(SampleScenario scenario)
        {
            var text = new System.Text.StringBuilder();
            foreach (Package package in scenario.Packages)
            {
                Order order = package.Order;
                text.Append($"{package.TrackingNumber}|{order.Pharmacy.Id}|{order.ServiceLevel}|{package.WeightKg};");
            }

            return text.ToString();
        }
    }
}
