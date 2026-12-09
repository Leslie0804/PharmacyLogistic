using PharmacyLogistics.DataStructures;

namespace PharmacyLogistics.Tests.DataStructures
{
    public class StaticReceptionBufferTests : ReceptionBufferContractTests
    {
        protected override IReceptionBuffer<T> CreateBuffer<T>() => new StaticReceptionBuffer<T>(4);

        [Theory]
        [InlineData(0)]
        [InlineData(-5)]
        public void Constructor_NonPositiveCapacity_ThrowsArgumentOutOfRangeException(int capacity)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new StaticReceptionBuffer<int>(capacity));
        }

        [Fact]
        public void Receive_WhenFull_ThrowsBufferFullExceptionAndKeepsItems()
        {
            var buffer = new StaticReceptionBuffer<int>(2);
            buffer.Receive(1);
            buffer.Receive(2);

            Assert.True(buffer.IsFull);
            var exception = Assert.Throws<BufferFullException>(() => buffer.Receive(3));
            Assert.Equal(2, exception.Capacity);
            Assert.Equal(2, buffer.Count);
        }

        [Fact]
        public void Receive_AfterWrapAround_KeepsFifoOrder()
        {
            var buffer = new StaticReceptionBuffer<int>(3);
            buffer.Receive(1);
            buffer.Receive(2);
            buffer.Receive(3);
            buffer.TakeNext();
            buffer.TakeNext();

            // Las casillas 0 y 1 quedaron libres: 4 y 5 se guardan dando la vuelta al arreglo.
            buffer.Receive(4);
            buffer.Receive(5);

            Assert.Equal(3, buffer.TakeNext());
            Assert.Equal(4, buffer.TakeNext());
            Assert.Equal(5, buffer.TakeNext());
        }

        [Fact]
        public void ToArray_AfterWrapAround_ReturnsArrivalOrder()
        {
            var buffer = new StaticReceptionBuffer<int>(3);
            buffer.Receive(1);
            buffer.Receive(2);
            buffer.Receive(3);
            buffer.TakeNext();
            buffer.Receive(4);

            Assert.Equal(new[] { 2, 3, 4 }, buffer.ToArray());
        }

        [Fact]
        public void CanReceive_ReportsRemainingSpace()
        {
            var buffer = new StaticReceptionBuffer<int>(4);
            buffer.Receive(1);

            Assert.True(buffer.CanReceive(3));
            Assert.False(buffer.CanReceive(4));
            Assert.True(buffer.CanReceive(0));
        }

        [Fact]
        public void Capacity_DoesNotChangeWithUse()
        {
            var buffer = new StaticReceptionBuffer<int>(3);
            buffer.Receive(1);

            Assert.Equal(3, buffer.Capacity);
            Assert.False(buffer.IsFull);
        }
    }
}
