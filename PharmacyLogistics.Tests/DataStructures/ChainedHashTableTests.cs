using PharmacyLogistics.DataStructures;

namespace PharmacyLogistics.Tests.DataStructures
{
    public class ChainedHashTableTests
    {
        /// <summary>Función hash de prueba que manda todas las claves a la misma cubeta (colisión total).</summary>
        private sealed class ConstantHash : IHashFunction<string>
        {
            public int ComputeHash(string key) => 7;
        }

        private static string TrackingKey(int number) => $"PL-{number:000000}";

        private static ChainedHashTable<string, int> CreateTable(int capacity) =>
            new(new PolynomialStringHash(), capacity);

        [Fact]
        public void VerificationValues_Capacity4_Insert20_AllRetrievableAndResized()
        {
            var table = CreateTable(4);
            for (int number = 1; number <= 20; number++)
            {
                table.Add(TrackingKey(number), number);
            }

            Assert.Equal(20, table.Count);
            for (int number = 1; number <= 20; number++)
            {
                Assert.Equal(number, table.Get(TrackingKey(number)));
            }

            Assert.True(table.ResizeCount >= 1);
            Assert.Equal(3, table.ResizeCount);
            Assert.Equal(39, table.Capacity);
            Assert.True(table.LoadFactor <= 0.75);
        }

        [Fact]
        public void VerificationValues_DuplicateKey_ThrowsDuplicateKeyException()
        {
            var table = CreateTable(4);
            table.Add("PL-000001", 1);

            var exception = Assert.Throws<DuplicateKeyException>(() => table.Add("PL-000001", 2));

            Assert.Contains("PL-000001", exception.Message);
            Assert.Equal(1, table.Count);
            Assert.Equal(1, table.Get("PL-000001"));
        }

        [Fact]
        public void VerificationValues_TryGetMissingKey_ReturnsFalse()
        {
            var table = CreateTable(4);
            table.Add("PL-000001", 1);

            Assert.False(table.TryGet("PL-999999", out _));
            Assert.False(table.ContainsKey("PL-999999"));
        }

        [Fact]
        public void Get_MissingKey_ThrowsItemNotFoundExceptionWithSpanishMessage()
        {
            var table = CreateTable(4);

            var exception = Assert.Throws<ItemNotFoundException>(() => table.Get("PL-000001"));
            Assert.Contains("tabla hash", exception.Message);
        }

        [Fact]
        public void Remove_ExistingKey_LeavesOthersRetrievable()
        {
            var table = CreateTable(4);
            for (int number = 1; number <= 10; number++)
            {
                table.Add(TrackingKey(number), number);
            }

            table.Remove(TrackingKey(5));

            Assert.Equal(9, table.Count);
            Assert.False(table.ContainsKey(TrackingKey(5)));
            Assert.Equal(6, table.Get(TrackingKey(6)));
            Assert.Throws<ItemNotFoundException>(() => table.Remove(TrackingKey(5)));
        }

        [Fact]
        public void Collisions_AllKeysInOneBucket_HeadMiddleAndTailRemovalsWork()
        {
            var table = new ChainedHashTable<string, int>(new ConstantHash(), 100);
            table.Add("A", 1);
            table.Add("B", 2);
            table.Add("C", 3);
            table.Add("D", 4);
            Assert.Equal(4, table.LongestChainLength);

            table.Remove("D");
            table.Remove("B");
            table.Remove("A");

            Assert.Equal(1, table.Count);
            Assert.Equal(3, table.Get("C"));
            Assert.Equal(1, table.LongestChainLength);
        }

        [Fact]
        public void TenThousandKeys_KeepShortChainsAndLoadFactor()
        {
            var table = new ChainedHashTable<string, int>(new PolynomialStringHash());
            for (int number = 1; number <= 10_000; number++)
            {
                table.Add(TrackingKey(number), number);
            }

            Assert.Equal(10_000, table.Count);
            Assert.True(table.LoadFactor <= 0.75);
            Assert.True(table.LongestChainLength < 20, $"cadena más larga: {table.LongestChainLength}");
        }

        [Fact]
        public void NullArguments_ThrowArgumentNullException()
        {
            var table = CreateTable(4);

            Assert.Throws<ArgumentNullException>(() => table.Add(null!, 1));
            Assert.Throws<ArgumentNullException>(() => table.TryGet(null!, out _));
            Assert.Throws<ArgumentNullException>(() => new ChainedHashTable<string, int>(null!));
            Assert.Throws<ArgumentOutOfRangeException>(() => CreateTable(0));
        }
    }
}
