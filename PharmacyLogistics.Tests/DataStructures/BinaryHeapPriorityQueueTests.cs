using PharmacyLogistics.DataStructures;

namespace PharmacyLogistics.Tests.DataStructures
{
    public class BinaryHeapPriorityQueueTests
    {
        /// <summary>Envío de prueba con la forma de los valores de verificación (nombre, Express, llegada).</summary>
        private sealed record Shipment(string Name, bool IsExpress, int Arrival);

        /// <summary>Express antes que Estándar; a igual prioridad, el de menor llegada (más antiguo) primero.</summary>
        private sealed class ShipmentComparer : IComparer<Shipment>
        {
            public int Compare(Shipment? first, Shipment? second)
            {
                int byPriority = first!.IsExpress.CompareTo(second!.IsExpress);
                return byPriority != 0 ? byPriority : second.Arrival.CompareTo(first.Arrival);
            }
        }

        private static readonly Shipment P1 = new("P1", IsExpress: false, Arrival: 1);
        private static readonly Shipment P2 = new("P2", IsExpress: true, Arrival: 2);
        private static readonly Shipment P3 = new("P3", IsExpress: false, Arrival: 3);
        private static readonly Shipment P4 = new("P4", IsExpress: true, Arrival: 4);

        private static readonly IComparer<int> MaxFirst = Comparer<int>.Default;

        private static string[] DequeueAllNames(IPriorityQueue<Shipment> queue)
        {
            var names = new string[queue.Count];
            for (int i = 0; i < names.Length; i++)
            {
                names[i] = queue.Dequeue().Name;
            }

            return names;
        }

        [Fact]
        public void VerificationValues_EnqueueP1ToP4_DequeuesP2P4P1P3()
        {
            var queue = new BinaryHeapPriorityQueue<Shipment>(new ShipmentComparer());
            queue.Enqueue(P1);
            queue.Enqueue(P2);
            queue.Enqueue(P3);
            queue.Enqueue(P4);

            Assert.Equal(new[] { "P2", "P4", "P1", "P3" }, DequeueAllNames(queue));
        }

        [Fact]
        public void VerificationValues_FloydHeapify_DequeuesP2P4P1P3()
        {
            var queue = new BinaryHeapPriorityQueue<Shipment>(new ShipmentComparer(), new[] { P1, P2, P3, P4 });

            Assert.Equal(new[] { "P2", "P4", "P1", "P3" }, DequeueAllNames(queue));
        }

        [Fact]
        public void Dequeue_Empty_ThrowsEmptyStructureExceptionWithSpanishMessage()
        {
            var queue = new BinaryHeapPriorityQueue<int>(MaxFirst);

            var exception = Assert.Throws<EmptyStructureException>(() => queue.Dequeue());
            Assert.Contains("cola de prioridad", exception.Message);
        }

        [Fact]
        public void TryDequeueAndPeek_Empty_ReportWithoutCorruptingState()
        {
            var queue = new BinaryHeapPriorityQueue<int>(MaxFirst);

            Assert.False(queue.TryDequeue(out _));
            Assert.Throws<EmptyStructureException>(() => queue.Peek());
            queue.Enqueue(5);
            Assert.Equal(5, queue.Dequeue());
        }

        [Fact]
        public void Peek_ReturnsHighestWithoutRemoving()
        {
            var queue = new BinaryHeapPriorityQueue<int>(MaxFirst, new[] { 3, 9, 4 });

            Assert.Equal(9, queue.Peek());
            Assert.Equal(3, queue.Count);
        }

        [Fact]
        public void Enqueue_BeyondInitialCapacity_GrowsAndKeepsOrder()
        {
            var queue = new BinaryHeapPriorityQueue<int>(MaxFirst, initialCapacity: 1);
            for (int value = 1; value <= 100; value++)
            {
                queue.Enqueue(value);
            }

            Assert.Equal(100, queue.Count);
            Assert.Equal(100, queue.Dequeue());
            Assert.Equal(99, queue.Dequeue());
        }

        [Fact]
        public void TenThousandRandomValues_DequeueInDescendingOrder()
        {
            var random = new Random(12345);
            var queue = new BinaryHeapPriorityQueue<int>(MaxFirst);
            for (int i = 0; i < 10_000; i++)
            {
                queue.Enqueue(random.Next(1_000_000));
            }

            int previous = int.MaxValue;
            while (queue.TryDequeue(out int current))
            {
                Assert.True(current <= previous, $"{current} salió después de {previous}");
                previous = current;
            }
        }

        [Fact]
        public void FloydHeapify_RandomValues_MatchesInsertionOneByOne()
        {
            var random = new Random(2026);
            int[] values = new int[500];
            for (int i = 0; i < values.Length; i++)
            {
                values[i] = random.Next(1000);
            }

            var heapified = new BinaryHeapPriorityQueue<int>(MaxFirst, values);
            var inserted = new BinaryHeapPriorityQueue<int>(MaxFirst);
            foreach (int value in values)
            {
                inserted.Enqueue(value);
            }

            Assert.Equal(inserted.ToArray(), heapified.ToArray());
        }

        [Fact]
        public void FloydHeapify_EmptyArray_CreatesEmptyQueueThatAcceptsItems()
        {
            var queue = new BinaryHeapPriorityQueue<int>(MaxFirst, Array.Empty<int>());

            Assert.True(queue.IsEmpty);
            queue.Enqueue(1);
            Assert.Equal(1, queue.Peek());
        }

        [Fact]
        public void TryRemove_MiddleItem_KeepsPriorityOrder()
        {
            var queue = new BinaryHeapPriorityQueue<int>(MaxFirst, new[] { 5, 9, 1, 7, 3 });

            Assert.True(queue.TryRemove(7));
            Assert.False(queue.TryRemove(42));
            Assert.Equal(new[] { 9, 5, 3, 1 }, queue.ToArray());
        }

        [Fact]
        public void ToArray_ReturnsPriorityOrderWithoutModifyingQueue()
        {
            var queue = new BinaryHeapPriorityQueue<Shipment>(new ShipmentComparer(), new[] { P1, P2, P3, P4 });

            Shipment[] ordered = queue.ToArray();

            Assert.Equal(new[] { P2, P4, P1, P3 }, ordered);
            Assert.Equal(4, queue.Count);
            Assert.Equal(P2, queue.Peek());
        }

        [Fact]
        public void NullArguments_ThrowArgumentNullException()
        {
            var queue = new BinaryHeapPriorityQueue<string>(StringComparer.Ordinal);

            Assert.Throws<ArgumentNullException>(() => queue.Enqueue(null!));
            Assert.Throws<ArgumentNullException>(() => new BinaryHeapPriorityQueue<string>(null!));
            Assert.Throws<ArgumentNullException>(
                () => new BinaryHeapPriorityQueue<string>(StringComparer.Ordinal, new[] { "a", null! }));
        }
    }
}
