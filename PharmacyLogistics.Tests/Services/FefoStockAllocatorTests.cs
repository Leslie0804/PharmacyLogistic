using PharmacyLogistics.Domain;
using PharmacyLogistics.Services;
using PharmacyLogistics.Tests.Domain;

namespace PharmacyLogistics.Tests.Services
{
    public class FefoStockAllocatorTests
    {
        private static readonly DateOnly DispatchDate = new(2026, 11, 20);

        private readonly FefoStockAllocator allocator = new(DispatchDate);

        // Lotes: L-LATE caduca en 2028, L-SOON en 2027 y L-EXPIRED ya caducó en la fecha de surtido.
        private static Medicine CreateMedicineWithThreeBatches()
        {
            Medicine medicine = TestEntities.CreateMedicine("MED-F", StorageType.Ambient);
            medicine.AddBatch(new Batch("L-LATE", new DateOnly(2028, 6, 1), 10));
            medicine.AddBatch(new Batch("L-EXPIRED", new DateOnly(2026, 10, 1), 50));
            medicine.AddBatch(new Batch("L-SOON", new DateOnly(2027, 1, 15), 5));
            return medicine;
        }

        private static int QuantityOf(Medicine medicine, string batchNumber)
        {
            foreach (Batch batch in medicine.GetBatches())
            {
                if (batch.BatchNumber == batchNumber)
                {
                    return batch.Quantity;
                }
            }

            throw new InvalidOperationException($"No existe el lote {batchNumber}.");
        }

        [Fact]
        public void Withdraw_TakesNearestExpirationFirst_ThenNext()
        {
            Medicine medicine = CreateMedicineWithThreeBatches();

            BatchWithdrawal[] withdrawals = allocator.Withdraw([new OrderLine(medicine, 8)]);

            Assert.Equal(2, withdrawals.Length);
            Assert.Equal(("L-SOON", 5), (withdrawals[0].Batch.BatchNumber, withdrawals[0].Quantity));
            Assert.Equal(("L-LATE", 3), (withdrawals[1].Batch.BatchNumber, withdrawals[1].Quantity));
            Assert.Equal((0, 7), (QuantityOf(medicine, "L-SOON"), QuantityOf(medicine, "L-LATE")));
        }

        [Fact]
        public void Withdraw_NeverUsesExpiredBatches()
        {
            Medicine medicine = CreateMedicineWithThreeBatches();

            allocator.Withdraw([new OrderLine(medicine, 15)]);

            Assert.Equal(50, QuantityOf(medicine, "L-EXPIRED"));
            Assert.Equal(0, medicine.AvailableStockOn(DispatchDate));
            Assert.Equal(MedicineStatus.OutOfStock, medicine.StatusOn(DispatchDate));
        }

        // Caso límite: hay 65 piezas en total pero solo 15 vigentes; pedir 16 se rechaza sin tocar ningún lote.
        [Fact]
        public void Withdraw_InsufficientValidStock_ThrowsAndChangesNothing()
        {
            Medicine medicine = CreateMedicineWithThreeBatches();

            var exception = Assert.Throws<DispatchException>(() => allocator.Withdraw([new OrderLine(medicine, 16)]));

            Assert.Contains("se piden 16 y hay 15", exception.Message);
            Assert.Equal(65, medicine.TotalStock);
        }

        // El mismo medicamento en dos renglones se suma (10 + 10 > 15); el otro medicamento tampoco se descuenta.
        [Fact]
        public void Withdraw_RepeatedMedicineIsSummed_AndWholeOrderIsAtomic()
        {
            Medicine medicine = CreateMedicineWithThreeBatches();
            Medicine other = TestEntities.CreateStockedMedicine("MED-OTHER", StorageType.Ambient, 30);
            OrderLine[] lines = [new(other, 5), new(medicine, 10), new(medicine, 10)];

            Assert.Throws<DispatchException>(() => allocator.Withdraw(lines));

            Assert.Equal((30, 65), (other.TotalStock, medicine.TotalStock));
        }

        [Fact]
        public void Restore_ReturnsUnitsToTheirOriginalBatches()
        {
            Medicine medicine = CreateMedicineWithThreeBatches();
            BatchWithdrawal[] withdrawals = allocator.Withdraw([new OrderLine(medicine, 15)]);
            Assert.Equal(MedicineStatus.OutOfStock, medicine.StatusOn(DispatchDate));

            allocator.Restore(withdrawals);

            Assert.Equal((5, 10, 50), (QuantityOf(medicine, "L-SOON"), QuantityOf(medicine, "L-LATE"),
                QuantityOf(medicine, "L-EXPIRED")));
            Assert.Equal(MedicineStatus.Available, medicine.StatusOn(DispatchDate));
        }

        [Fact]
        public void Medicine_FefoOrderSkipsExpiredAndEmptyBatches()
        {
            Medicine medicine = CreateMedicineWithThreeBatches();

            Batch[] fefo = medicine.GetBatchesInFefoOrder(DispatchDate);

            Assert.Equal(new[] { "L-SOON", "L-LATE" }, new[] { fefo[0].BatchNumber, fefo[1].BatchNumber });
            Assert.Equal(2, fefo.Length);
        }

        [Fact]
        public void NullArguments_ThrowArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => allocator.Withdraw(null!));
            Assert.Throws<ArgumentNullException>(() => allocator.Restore(null!));
        }
    }
}
