using PharmacyLogistics.Domain;

namespace PharmacyLogistics.Tests.Domain
{
    public class MedicineTests
    {
        private static readonly DateOnly Expiration = new(2027, 6, 30);

        [Fact]
        public void AddBatch_AccumulatesBatchesAndStock()
        {
            Medicine medicine = TestEntities.CreateMedicine("MED-001", StorageType.Ambient);

            medicine.AddBatch(new Batch("L-01", Expiration, 10));
            medicine.AddBatch(new Batch("L-02", Expiration, 5));

            Assert.Equal(2, medicine.BatchCount);
            Assert.Equal(15, medicine.TotalStock);
        }

        [Fact]
        public void AddBatch_DuplicateNumber_ThrowsDomainValidationException()
        {
            Medicine medicine = TestEntities.CreateMedicine("MED-001", StorageType.Ambient);
            medicine.AddBatch(new Batch("L-01", Expiration, 10));

            Assert.Throws<DomainValidationException>(() => medicine.AddBatch(new Batch("L-01", Expiration, 3)));
        }

        [Fact]
        public void RemoveBatch_RemovesOnlyThatBatch()
        {
            Medicine medicine = TestEntities.CreateMedicine("MED-001", StorageType.Ambient);
            medicine.AddBatch(new Batch("L-01", Expiration, 10));
            medicine.AddBatch(new Batch("L-02", Expiration, 5));

            medicine.RemoveBatch("L-01");

            Batch[] batches = medicine.GetBatches();
            Assert.Single(batches);
            Assert.Equal("L-02", batches[0].BatchNumber);
        }

        [Fact]
        public void RemoveBatch_Missing_ThrowsDomainValidationException()
        {
            Medicine medicine = TestEntities.CreateMedicine("MED-001", StorageType.Ambient);

            Assert.Throws<DomainValidationException>(() => medicine.RemoveBatch("L-99"));
        }

        [Fact]
        public void Batch_IsExpiredOnlyAfterExpirationDay()
        {
            var batch = new Batch("L-01", Expiration, 1);

            Assert.False(batch.IsExpiredOn(Expiration));
            Assert.True(batch.IsExpiredOn(Expiration.AddDays(1)));
        }
    }
}
