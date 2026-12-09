using PharmacyLogistics.DataStructures;

namespace PharmacyLogistics.Tests.DataStructures
{
    public class LinkedStackTests
    {
        [Fact]
        public void VerificationValues_Push1_2_3_PopsIn3_2_1()
        {
            var stack = new LinkedStack<int>();
            stack.Push(1);
            stack.Push(2);
            stack.Push(3);

            Assert.Equal(3, stack.Pop());
            Assert.Equal(2, stack.Pop());
            Assert.Equal(1, stack.Pop());
            Assert.True(stack.IsEmpty);
        }

        [Fact]
        public void Pop_Empty_ThrowsEmptyStructureExceptionWithSpanishMessage()
        {
            var stack = new LinkedStack<int>();

            var exception = Assert.Throws<EmptyStructureException>(() => stack.Pop());
            Assert.Contains("la pila", exception.Message);
        }

        [Fact]
        public void TryPopAndPeek_Empty_ReportWithoutCorruptingState()
        {
            var stack = new LinkedStack<int>();

            Assert.False(stack.TryPop(out _));
            Assert.Throws<EmptyStructureException>(() => stack.Peek());
            stack.Push(4);
            Assert.Equal(4, stack.Peek());
        }

        [Fact]
        public void Peek_ReturnsTopWithoutRemoving()
        {
            var stack = new LinkedStack<int>();
            stack.Push(1);
            stack.Push(2);

            Assert.Equal(2, stack.Peek());
            Assert.Equal(2, stack.Count);
        }

        [Fact]
        public void ToArray_ReturnsTopToBottomWithoutModifyingStack()
        {
            var stack = new LinkedStack<int>();
            stack.Push(1);
            stack.Push(2);
            stack.Push(3);

            Assert.Equal(new[] { 3, 2, 1 }, stack.ToArray());
            Assert.Equal(3, stack.Count);
        }

        [Fact]
        public void PopAll_ThenPush_WorksAgain()
        {
            var stack = new LinkedStack<int>();
            stack.Push(1);
            stack.Pop();

            stack.Push(2);

            Assert.Equal(new[] { 2 }, stack.ToArray());
        }

        [Fact]
        public void Push_Null_ThrowsArgumentNullException()
        {
            var stack = new LinkedStack<string>();

            Assert.Throws<ArgumentNullException>(() => stack.Push(null!));
        }
    }
}
