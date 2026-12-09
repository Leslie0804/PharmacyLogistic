using PharmacyLogistics.DataStructures;
using Xunit.Abstractions;

namespace PharmacyLogistics.Tests.DataStructures
{
    /// <summary>
    /// Mide los bytes que reserva cada buffer con <see cref="GC.GetAllocatedBytesForCurrentThread"/>.
    /// Los elementos se crean antes de medir, así solo se cuenta la memoria del buffer.
    /// </summary>
    [Trait("Category", "Benchmark")]
    public class ReceptionBufferMemoryTests
    {
        private const int Capacity = 10_000;
        private static readonly int[] ItemCounts = { 0, 1_000, 2_500, 5_000, 10_000 };

        private readonly ITestOutputHelper output;

        public ReceptionBufferMemoryTests(ITestOutputHelper output)
        {
            this.output = output;
        }

        [BenchmarkFact]
        public void AllocatedBytes_StaticIsConstant_DynamicGrowsPerItem()
        {
            object[] items = CreateItems(Capacity);
            MeasureStatic(items, Capacity);
            MeasureDynamic(items, Capacity);

            output.WriteLine($"Capacidad del buffer estático: {Capacity:N0}");
            output.WriteLine("Elementos | Estático (bytes) | Dinámico (bytes) | Dinámico por elemento");
            long staticBytesWhenEmpty = MeasureStatic(items, 0);
            foreach (int count in ItemCounts)
            {
                long staticBytes = MeasureStatic(items, count);
                long dynamicBytes = MeasureDynamic(items, count);
                string perItem = count == 0 ? "-" : $"{(double)dynamicBytes / count:0.00}";
                output.WriteLine($"{count,9:N0} | {staticBytes,16:N0} | {dynamicBytes,16:N0} | {perItem}");

                Assert.Equal(staticBytesWhenEmpty, staticBytes);
            }
        }

        private static object[] CreateItems(int count)
        {
            var items = new object[count];
            for (int i = 0; i < count; i++)
            {
                items[i] = new object();
            }

            return items;
        }

        private static long MeasureStatic(object[] items, int count)
        {
            long before = GC.GetAllocatedBytesForCurrentThread();
            var buffer = new StaticReceptionBuffer<object>(Capacity);
            Fill(buffer, items, count);
            long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
            GC.KeepAlive(buffer);
            return allocated;
        }

        private static long MeasureDynamic(object[] items, int count)
        {
            long before = GC.GetAllocatedBytesForCurrentThread();
            var buffer = new DynamicReceptionBuffer<object>();
            Fill(buffer, items, count);
            long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
            GC.KeepAlive(buffer);
            return allocated;
        }

        private static void Fill(IReceptionBuffer<object> buffer, object[] items, int count)
        {
            for (int i = 0; i < count; i++)
            {
                buffer.Receive(items[i]);
            }
        }
    }
}
