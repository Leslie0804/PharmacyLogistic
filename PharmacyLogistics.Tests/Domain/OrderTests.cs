using PharmacyLogistics.Domain;

namespace PharmacyLogistics.Tests.Domain
{
    public class OrderTests
    {
        [Fact]
        public void DispatchPriority_ValuesFollowExpressControlledRefrigeratedStandard()
        {
            Assert.True(DispatchPriority.Express > DispatchPriority.Controlled);
            Assert.True(DispatchPriority.Controlled > DispatchPriority.Refrigerated);
            Assert.True(DispatchPriority.Refrigerated > DispatchPriority.Standard);
        }

        [Fact]
        public void DispatchPriority_ExpressServiceDominatesContents()
        {
            Order order = TestEntities.CreateOrder(
                ServiceLevel.Express, StorageType.Controlled, StorageType.Refrigerated);

            Assert.Equal(DispatchPriority.Express, order.DispatchPriority);
        }

        [Fact]
        public void DispatchPriority_StandardWithControlled_IsControlled()
        {
            Order order = TestEntities.CreateOrder(
                ServiceLevel.Standard, StorageType.Refrigerated, StorageType.Controlled);

            Assert.Equal(DispatchPriority.Controlled, order.DispatchPriority);
        }

        [Fact]
        public void DispatchPriority_StandardWithRefrigerated_IsRefrigerated()
        {
            Order order = TestEntities.CreateOrder(
                ServiceLevel.Standard, StorageType.Ambient, StorageType.Refrigerated);

            Assert.Equal(DispatchPriority.Refrigerated, order.DispatchPriority);
        }

        [Fact]
        public void DispatchPriority_StandardWithAmbientOnly_IsStandard()
        {
            Order order = TestEntities.CreateOrder(ServiceLevel.Standard, StorageType.Ambient);

            Assert.Equal(DispatchPriority.Standard, order.DispatchPriority);
        }

        [Fact]
        public void AddLine_GrowsLinesAndTotalWeight()
        {
            Order order = TestEntities.CreateOrder(ServiceLevel.Standard);

            order.AddLine(new OrderLine(TestEntities.CreateMedicine("A", StorageType.Ambient, 0.5), 4));
            order.AddLine(new OrderLine(TestEntities.CreateMedicine("B", StorageType.Refrigerated, 1.0), 1));

            Assert.Equal(2, order.LineCount);
            Assert.Equal(3.0, order.TotalWeightKg, precision: 6);
            Assert.True(order.RequiresColdChain);
        }

        [Fact]
        public void AddLine_Null_ThrowsDomainValidationException()
        {
            Order order = TestEntities.CreateOrder(ServiceLevel.Standard);

            Assert.Throws<DomainValidationException>(() => order.AddLine(null!));
        }

        [Fact]
        public void Package_FromOrderWithoutLines_ThrowsDomainValidationException()
        {
            Order order = TestEntities.CreateOrder(ServiceLevel.Standard);

            Assert.Throws<DomainValidationException>(() => new Package("PL-000001", order));
        }

        [Fact]
        public void Package_CapturesWeightUrgencyColdChainAndDestination()
        {
            Order order = TestEntities.CreateOrder(ServiceLevel.Standard, StorageType.Refrigerated);

            var package = new Package("PL-000001", order);

            Assert.Equal(order.TotalWeightKg, package.WeightKg);
            Assert.Equal(DispatchPriority.Refrigerated, package.Urgency);
            Assert.True(package.RequiresColdChain);
            Assert.Equal("58000", package.PostalCode);
        }
    }
}
