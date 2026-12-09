using PharmacyLogistics.DataStructures;

namespace PharmacyLogistics.Tests.DataStructures
{
    public class LinkedSequenceTests
    {
        private static LinkedSequence<int> CreateWith(params int[] values)
        {
            var sequence = new LinkedSequence<int>();
            foreach (int value in values)
            {
                sequence.Add(value);
            }

            return sequence;
        }

        [Fact]
        public void NewSequence_IsEmpty()
        {
            var sequence = new LinkedSequence<int>();

            Assert.True(sequence.IsEmpty);
            Assert.Equal(0, sequence.Count);
            Assert.Empty(sequence.ToArray());
        }

        [Fact]
        public void Add_ThreeItems_KeepsInsertionOrder()
        {
            LinkedSequence<int> sequence = CreateWith(1, 2, 3);

            Assert.Equal(3, sequence.Count);
            Assert.Equal(new[] { 1, 2, 3 }, sequence.ToArray());
        }

        [Theory]
        [InlineData(1, new[] { 2, 3 })]
        [InlineData(2, new[] { 1, 3 })]
        [InlineData(3, new[] { 1, 2 })]
        public void Remove_FirstMiddleOrLast_KeepsRemainingOrder(int valueToRemove, int[] expected)
        {
            LinkedSequence<int> sequence = CreateWith(1, 2, 3);

            sequence.Remove(valueToRemove);

            Assert.Equal(expected, sequence.ToArray());
            Assert.Equal(2, sequence.Count);
        }

        [Fact]
        public void Remove_OnlyItem_LeavesEmptySequenceThatAcceptsNewItems()
        {
            LinkedSequence<int> sequence = CreateWith(7);

            sequence.Remove(7);
            sequence.Add(8);

            Assert.Equal(new[] { 8 }, sequence.ToArray());
        }

        [Fact]
        public void Remove_LastItem_ThenAdd_AppendsAfterNewTail()
        {
            LinkedSequence<int> sequence = CreateWith(1, 2, 3);

            sequence.Remove(3);
            sequence.Add(4);

            Assert.Equal(new[] { 1, 2, 4 }, sequence.ToArray());
        }

        [Fact]
        public void Remove_MissingItem_ThrowsItemNotFoundException()
        {
            LinkedSequence<int> sequence = CreateWith(1, 2);

            Assert.Throws<ItemNotFoundException>(() => sequence.Remove(9));
        }

        [Fact]
        public void TryRemove_MissingItem_ReturnsFalseAndKeepsItems()
        {
            LinkedSequence<int> sequence = CreateWith(1, 2);

            Assert.False(sequence.TryRemove(9));
            Assert.Equal(2, sequence.Count);
        }

        [Fact]
        public void Add_Null_ThrowsArgumentNullException()
        {
            var sequence = new LinkedSequence<string>();

            Assert.Throws<ArgumentNullException>(() => sequence.Add(null!));
        }

        [Fact]
        public void Contains_ReportsPresentAndMissingItems()
        {
            LinkedSequence<int> sequence = CreateWith(1, 2, 3);

            Assert.True(sequence.Contains(2));
            Assert.False(sequence.Contains(5));
        }

        [Fact]
        public void TryFind_ReturnsFirstMatchingItem()
        {
            LinkedSequence<int> sequence = CreateWith(1, 4, 6);

            bool found = sequence.TryFind(value => value % 2 == 0, out int item);

            Assert.True(found);
            Assert.Equal(4, item);
        }

        [Fact]
        public void Find_NoMatch_ThrowsItemNotFoundException()
        {
            LinkedSequence<int> sequence = CreateWith(1, 3);

            Assert.Throws<ItemNotFoundException>(() => sequence.Find(value => value > 10));
        }

        [Fact]
        public void TryFind_NullCondition_ThrowsArgumentNullExceptionWithSpanishMessage()
        {
            LinkedSequence<int> sequence = CreateWith(1);

            var exception = Assert.Throws<ArgumentNullException>(() => sequence.TryFind(null!, out _));
            Assert.Contains("condición de búsqueda", exception.Message);
        }

        [Fact]
        public void Clear_RemovesAllItems()
        {
            LinkedSequence<int> sequence = CreateWith(1, 2, 3);

            sequence.Clear();
            sequence.Add(5);

            Assert.Equal(new[] { 5 }, sequence.ToArray());
        }

        [Fact]
        public void ToArray_ReturnsIndependentCopy()
        {
            LinkedSequence<int> sequence = CreateWith(1, 2);

            int[] copy = sequence.ToArray();
            copy[0] = 99;

            Assert.Equal(new[] { 1, 2 }, sequence.ToArray());
        }
    }
}
