using PharmacyLogistics.DataStructures;

namespace PharmacyLogistics.Tests.DataStructures
{
    /// <summary>
    /// Pruebas del contrato <see cref="IReceptionBuffer{T}"/>: las ejecutan el buffer estático y el dinámico.
    /// </summary>
    public abstract class ReceptionBufferContractTests
    {
        protected abstract IReceptionBuffer<T> CreateBuffer<T>();

        [Fact]
        public void NewBuffer_IsEmpty()
        {
            IReceptionBuffer<int> buffer = CreateBuffer<int>();

            Assert.True(buffer.IsEmpty);
            Assert.Equal(0, buffer.Count);
        }

        [Fact]
        public void TakeNext_ReturnsItemsInArrivalOrder()
        {
            IReceptionBuffer<int> buffer = CreateBuffer<int>();
            buffer.Receive(1);
            buffer.Receive(2);
            buffer.Receive(3);

            Assert.Equal(1, buffer.TakeNext());
            Assert.Equal(2, buffer.TakeNext());
            Assert.Equal(3, buffer.TakeNext());
            Assert.True(buffer.IsEmpty);
        }

        [Fact]
        public void ReceiveAndTake_Interleaved_KeepsFifoOrder()
        {
            IReceptionBuffer<int> buffer = CreateBuffer<int>();
            buffer.Receive(1);
            buffer.Receive(2);
            buffer.TakeNext();
            buffer.Receive(3);

            Assert.Equal(2, buffer.TakeNext());
            Assert.Equal(3, buffer.TakeNext());
        }

        [Fact]
        public void TakeNext_Empty_ThrowsEmptyStructureExceptionWithSpanishMessage()
        {
            IReceptionBuffer<int> buffer = CreateBuffer<int>();

            var exception = Assert.Throws<EmptyStructureException>(() => buffer.TakeNext());
            Assert.Contains("no tiene elementos", exception.Message);
        }

        [Fact]
        public void TryTakeNext_Empty_ReturnsFalse()
        {
            IReceptionBuffer<int> buffer = CreateBuffer<int>();

            Assert.False(buffer.TryTakeNext(out _));
        }

        [Fact]
        public void TakeAll_ThenReceive_WorksAgain()
        {
            IReceptionBuffer<int> buffer = CreateBuffer<int>();
            buffer.Receive(1);
            buffer.TakeNext();

            buffer.Receive(2);

            Assert.Equal(1, buffer.Count);
            Assert.Equal(2, buffer.TakeNext());
        }

        [Fact]
        public void ToArray_ReturnsArrivalOrderWithoutModifyingBuffer()
        {
            IReceptionBuffer<int> buffer = CreateBuffer<int>();
            buffer.Receive(1);
            buffer.Receive(2);
            buffer.Receive(3);
            buffer.TakeNext();

            Assert.Equal(new[] { 2, 3 }, buffer.ToArray());
            Assert.Equal(2, buffer.Count);
        }

        [Fact]
        public void CanReceive_NegativeCount_ThrowsArgumentOutOfRangeException()
        {
            IReceptionBuffer<int> buffer = CreateBuffer<int>();

            Assert.Throws<ArgumentOutOfRangeException>(() => buffer.CanReceive(-1));
        }

        [Fact]
        public void Receive_Null_ThrowsArgumentNullException()
        {
            IReceptionBuffer<string> buffer = CreateBuffer<string>();

            Assert.Throws<ArgumentNullException>(() => buffer.Receive(null!));
        }
    }
}
