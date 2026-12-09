using PharmacyLogistics.DataStructures;

namespace PharmacyLogistics.Tests.DataStructures
{
    public class DynamicReceptionBufferTests : ReceptionBufferContractTests
    {
        protected override IReceptionBuffer<T> CreateBuffer<T>() => new DynamicReceptionBuffer<T>();

        [Fact]
        public void Receive_ManyItems_IsNeverFullAndKeepsOrder()
        {
            var buffer = new DynamicReceptionBuffer<int>();
            for (int i = 0; i < 10_000; i++)
            {
                buffer.Receive(i);
            }

            Assert.False(buffer.IsFull);
            Assert.Equal(10_000, buffer.Count);
            Assert.Equal(0, buffer.TakeNext());
            Assert.Equal(1, buffer.TakeNext());
        }

        [Fact]
        public void CanReceive_AnyCount_IsAlwaysTrue()
        {
            var buffer = new DynamicReceptionBuffer<int>();

            Assert.True(buffer.CanReceive(1_000_000));
        }
    }
}
