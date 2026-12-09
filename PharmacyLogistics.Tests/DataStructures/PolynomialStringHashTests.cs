using PharmacyLogistics.DataStructures;

namespace PharmacyLogistics.Tests.DataStructures
{
    public class PolynomialStringHashTests
    {
        private readonly PolynomialStringHash hash = new();

        [Fact]
        public void ComputeHash_KnownValues_FollowHornerFormula()
        {
            Assert.Equal(0, hash.ComputeHash(string.Empty));
            Assert.Equal(97, hash.ComputeHash("a"));
            Assert.Equal(97 * 31 + 98, hash.ComputeHash("ab"));
        }

        [Fact]
        public void ComputeHash_IsDeterministicAndPositionSensitive()
        {
            Assert.Equal(hash.ComputeHash("PL-000123"), hash.ComputeHash("PL-000123"));
            Assert.NotEqual(hash.ComputeHash("PL-12"), hash.ComputeHash("PL-21"));
        }

        [Fact]
        public void ComputeHash_LongKeysThatOverflow_AreNeverNegative()
        {
            var random = new Random(12345);
            for (int i = 0; i < 1_000; i++)
            {
                char[] characters = new char[40];
                for (int j = 0; j < characters.Length; j++)
                {
                    characters[j] = (char)random.Next(32, 0xFFFF);
                }

                Assert.True(hash.ComputeHash(new string(characters)) >= 0);
            }
        }

        [Fact]
        public void ComputeHash_Null_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => hash.ComputeHash(null!));
        }
    }
}
