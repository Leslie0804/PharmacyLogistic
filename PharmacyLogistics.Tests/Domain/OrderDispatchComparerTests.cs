using PharmacyLogistics.DataStructures;
using PharmacyLogistics.Domain;
using PharmacyLogistics.Tests.Services;

namespace PharmacyLogistics.Tests.Domain
{
    public class OrderDispatchComparerTests
    {
        private static readonly OrderDispatchComparer Comparer = new();

        private static Order Standard(long arrival) =>
            DispatchTestScenario.CreateOrder(arrival, ServiceLevel.Standard, StorageType.Ambient);

        private static Order Express(long arrival) =>
            DispatchTestScenario.CreateOrder(arrival, ServiceLevel.Express, StorageType.Ambient);

        [Fact]
        public void VerificationValues_RealOrdersP1ToP4_DispatchP2P4P1P3()
        {
            var queue = new BinaryHeapPriorityQueue<Order>(Comparer);
            queue.Enqueue(Standard(1));
            queue.Enqueue(Express(2));
            queue.Enqueue(Standard(3));
            queue.Enqueue(Express(4));

            string[] ids = new string[4];
            for (int i = 0; i < ids.Length; i++)
            {
                ids[i] = queue.Dequeue().Id;
            }

            Assert.Equal(new[] { "PED-0002", "PED-0004", "PED-0001", "PED-0003" }, ids);
        }

        [Fact]
        public void Compare_ExpressBeforeStandard_RefrigeratedOrderIsExpress()
        {
            Order express = Express(4);
            Order controlled = DispatchTestScenario.CreateOrder(3, ServiceLevel.Standard, StorageType.Controlled);
            Order refrigerated = DispatchTestScenario.CreateOrder(2, ServiceLevel.Standard, StorageType.Refrigerated);
            Order standard = Standard(1);

            Assert.True(Comparer.Compare(express, controlled) > 0);
            Assert.Equal(ServiceLevel.Express, refrigerated.ServiceLevel);
            Assert.True(Comparer.Compare(refrigerated, express) > 0);
            Assert.True(Comparer.Compare(controlled, standard) < 0);
        }

        [Fact]
        public void Compare_SamePriority_OlderArrivalGoesFirst()
        {
            Assert.True(Comparer.Compare(Standard(1), Standard(2)) > 0);
            Assert.True(Comparer.Compare(Standard(2), Standard(1)) < 0);
            Assert.Equal(0, Comparer.Compare(Standard(5), Standard(5)));
        }

        [Fact]
        public void Compare_Null_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => Comparer.Compare(null, Standard(1)));
            Assert.Throws<ArgumentNullException>(() => Comparer.Compare(Standard(1), null));
        }
    }
}
