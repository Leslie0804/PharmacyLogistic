using PharmacyLogistics.Domain;

namespace PharmacyLogistics.Tests.Domain
{
    public class DomainValidationTests
    {
        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(double.NaN)]
        [InlineData(double.PositiveInfinity)]
        public void Medicine_NonPositiveOrInvalidWeight_Throws(double weightKg)
        {
            Assert.Throws<DomainValidationException>(
                () => TestEntities.CreateMedicine("MED-001", StorageType.Ambient, weightKg));
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public void Medicine_BlankCode_Throws(string code)
        {
            Assert.Throws<DomainValidationException>(() => TestEntities.CreateMedicine(code, StorageType.Ambient));
        }

        [Fact]
        public void Medicine_UndefinedStorageType_Throws()
        {
            Assert.Throws<DomainValidationException>(
                () => TestEntities.CreateMedicine("MED-001", (StorageType)99));
        }

        [Theory]
        [InlineData("123")]
        [InlineData("12a45")]
        [InlineData("123456")]
        public void DistributionNode_InvalidPostalCode_Throws(string postalCode)
        {
            Assert.Throws<DomainValidationException>(() => new DistributionNode
            {
                Id = "FAR-01",
                Name = "Farmacia",
                NodeType = NodeType.Pharmacy,
                PostalCode = postalCode,
                X = 0,
                Y = 0
            });
        }

        [Fact]
        public void RoadEdge_SameNodeAtBothEnds_Throws()
        {
            DistributionNode node = TestEntities.CreatePharmacy();

            Assert.Throws<DomainValidationException>(() => new RoadEdge(node, node, 5));
        }

        [Fact]
        public void RoadEdge_NonPositiveDistance_Throws()
        {
            DistributionNode from = TestEntities.CreatePharmacy("FAR-01");
            DistributionNode to = TestEntities.CreatePharmacy("FAR-02");

            Assert.Throws<DomainValidationException>(() => new RoadEdge(from, to, 0));
        }

        [Fact]
        public void Order_WithNonPharmacyNode_Throws()
        {
            DistributionNode warehouse = TestEntities.CreateNode("ALM-01", NodeType.Warehouse);

            var exception = Assert.Throws<DomainValidationException>(() => CreateOrderFor(warehouse));
            Assert.Contains("farmacia", exception.Message);
        }

        [Fact]
        public void Order_NullPharmacy_Throws()
        {
            Assert.Throws<DomainValidationException>(() => CreateOrderFor(null!));
        }

        [Fact]
        public void Batch_WithdrawAndRestore_UpdateQuantity()
        {
            var batch = new Batch("L-01", new DateOnly(2027, 1, 1), 10);

            batch.Withdraw(4);
            Assert.Equal(6, batch.Quantity);
            var exception = Assert.Throws<DomainValidationException>(() => batch.Withdraw(7));
            Assert.Contains("solo quedan 6", exception.Message);
            Assert.Throws<DomainValidationException>(() => batch.Withdraw(0));
            batch.Restore(4);
            Assert.Equal(10, batch.Quantity);
            Assert.Throws<DomainValidationException>(() => batch.Restore(0));
        }

        private static Order CreateOrderFor(DistributionNode pharmacy) => new()
        {
            Id = "PED-01",
            Pharmacy = pharmacy,
            ServiceLevel = ServiceLevel.Standard,
            ArrivalSequence = 1
        };

        [Fact]
        public void Batch_ZeroQuantity_Throws()
        {
            Assert.Throws<DomainValidationException>(() => new Batch("L-01", new DateOnly(2027, 1, 1), 0));
        }

        [Fact]
        public void Order_ZeroArrivalSequence_Throws()
        {
            Assert.Throws<DomainValidationException>(() => new Order
            {
                Id = "PED-01",
                Pharmacy = TestEntities.CreatePharmacy(),
                ServiceLevel = ServiceLevel.Standard,
                ArrivalSequence = 0
            });
        }

        [Fact]
        public void Vehicle_NonPositiveCapacity_Throws()
        {
            Assert.Throws<DomainValidationException>(() => Vehicle.CreateStandard("ABC-123", 0));
        }

        [Fact]
        public void Exception_MessageIncludesSubjectAndReason()
        {
            var exception = Assert.Throws<DomainValidationException>(
                () => TestEntities.CreateMedicine("MED-001", StorageType.Ambient, -1));

            Assert.Contains("peso del medicamento", exception.Message);
            Assert.Contains("mayor que cero", exception.Message);
        }
    }
}
