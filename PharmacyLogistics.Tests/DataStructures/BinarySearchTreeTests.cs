using PharmacyLogistics.DataStructures;

namespace PharmacyLogistics.Tests.DataStructures
{
    public class BinarySearchTreeTests
    {
        private static BinarySearchTree<int, int> CreateVerificationTree()
        {
            var tree = new BinarySearchTree<int, int>(Comparer<int>.Default);
            foreach (int key in new[] { 50, 30, 70, 20, 40, 60, 80 })
            {
                tree.Insert(key, key);
            }

            return tree;
        }

        [Fact]
        public void VerificationValues_Insert_InOrderIsSorted()
        {
            var tree = CreateVerificationTree();

            Assert.Equal(new[] { 20, 30, 40, 50, 60, 70, 80 }, tree.ToInOrderArray());
            Assert.Equal(50, tree.RootKey);
            Assert.Equal(3, tree.Height);
        }

        [Fact]
        public void VerificationValues_RemoveLeafOneChildTwoChildren_RootBecomes60()
        {
            var tree = CreateVerificationTree();

            tree.Remove(20);
            Assert.Equal(new[] { 30, 40, 50, 60, 70, 80 }, tree.ToInOrderArray());
            tree.Remove(30);
            Assert.Equal(new[] { 40, 50, 60, 70, 80 }, tree.ToInOrderArray());
            tree.Remove(50);

            Assert.Equal(new[] { 40, 60, 70, 80 }, tree.ToInOrderArray());
            Assert.Equal(60, tree.RootKey);
            Assert.Equal(4, tree.Count);
        }

        [Fact]
        public void FindAndTryFind_ExistingAndMissingKeys()
        {
            var tree = CreateVerificationTree();

            Assert.Equal(60, tree.Find(60));
            Assert.False(tree.TryFind(65, out _));
            var exception = Assert.Throws<ItemNotFoundException>(() => tree.Find(65));
            Assert.Contains("árbol binario de búsqueda", exception.Message);
        }

        [Fact]
        public void Insert_DuplicateKey_ThrowsAndKeepsTree()
        {
            var tree = CreateVerificationTree();

            Assert.Throws<DuplicateKeyException>(() => tree.Insert(40, 400));
            Assert.Equal(7, tree.Count);
            Assert.Equal(40, tree.Find(40));
        }

        [Fact]
        public void Remove_MissingKey_ThrowsItemNotFoundException()
        {
            var tree = CreateVerificationTree();

            Assert.Throws<ItemNotFoundException>(() => tree.Remove(99));
            Assert.Equal(7, tree.Count);
        }

        [Fact]
        public void Remove_RootUntilEmpty_LeavesValidEmptyTree()
        {
            var tree = CreateVerificationTree();
            foreach (int key in new[] { 50, 60, 70, 80, 40, 30, 20 })
            {
                tree.Remove(key);
            }

            Assert.Equal(0, tree.Count);
            Assert.Equal(0, tree.Height);
            Assert.Empty(tree.ToInOrderArray());
            Assert.Throws<EmptyStructureException>(() => tree.RootKey);
        }

        [Fact]
        public void SortedInsertion_DegeneratesIntoListWithoutStackOverflow()
        {
            var tree = new BinarySearchTree<int, int>(Comparer<int>.Default);
            for (int key = 1; key <= 10_000; key++)
            {
                tree.Insert(key, key);
            }

            Assert.Equal(10_000, tree.Height);
            int[] ordered = tree.ToInOrderArray();
            Assert.Equal(1, ordered[0]);
            Assert.Equal(10_000, ordered[^1]);
        }

        [Fact]
        public void RandomInsertion_ThousandKeys_StaysShallowAndSorted()
        {
            BinarySearchTree<int, int> tree = CreateRandomTree(1_000, new Random(2026));

            int[] ordered = tree.ToInOrderArray();
            for (int i = 1; i < ordered.Length; i++)
            {
                Assert.True(ordered[i - 1] < ordered[i]);
            }

            Assert.True(tree.Height < 40, $"altura: {tree.Height}");
        }

        // Inserta claves aleatorias distintas hasta tener la cantidad pedida (las repetidas se descartan).
        private static BinarySearchTree<int, int> CreateRandomTree(int count, Random random)
        {
            var tree = new BinarySearchTree<int, int>(Comparer<int>.Default);
            while (tree.Count < count)
            {
                int key = random.Next(1_000_000);
                if (!tree.TryFind(key, out _))
                {
                    tree.Insert(key, key);
                }
            }

            return tree;
        }

        [Fact]
        public void NullArguments_ThrowArgumentNullException()
        {
            var tree = new BinarySearchTree<string, int>(StringComparer.Ordinal);

            Assert.Throws<ArgumentNullException>(() => tree.Insert(null!, 1));
            Assert.Throws<ArgumentNullException>(() => tree.TryFind(null!, out _));
            Assert.Throws<ArgumentNullException>(() => new BinarySearchTree<string, int>(null!));
        }
    }
}
