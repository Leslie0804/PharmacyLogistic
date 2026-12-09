using PharmacyLogistics.Domain;
using PharmacyLogistics.Services;
using PharmacyLogistics.Tests.Domain;

namespace PharmacyLogistics.Tests.Services
{
    public class OrderDraftTests
    {
        private static readonly Medicine Paracetamol = TestEntities.CreateMedicine("MED-0001", StorageType.Ambient);
        private static readonly Medicine Insulin = TestEntities.CreateMedicine("MED-0002", StorageType.Refrigerated);

        [Fact]
        public void AddLine_SameMedicineTwice_AddsQuantitiesInOneLine()
        {
            var draft = new OrderDraft();
            draft.AddLine(Paracetamol, 2);
            draft.AddLine(Insulin, 1);
            draft.AddLine(Paracetamol, 3);

            Assert.Equal(2, draft.LineCount);
            OrderLine[] lines = draft.GetLines();
            Assert.Equal("MED-0002", lines[0].Medicine.Code);
            Assert.Equal(5, lines[1].Quantity);
        }

        [Fact]
        public void RemoveLine_ExistingAndMissing()
        {
            var draft = new OrderDraft();
            draft.AddLine(Paracetamol, 1);

            draft.RemoveLine("MED-0001");

            Assert.Equal(0, draft.LineCount);
            Assert.Throws<DispatchException>(() => draft.RemoveLine("MED-0001"));
        }

        [Fact]
        public void AddLine_InvalidQuantity_ThrowsAndKeepsDraft()
        {
            var draft = new OrderDraft();
            draft.AddLine(Paracetamol, 1);

            Assert.Throws<DomainValidationException>(() => draft.AddLine(Insulin, 0));
            Assert.Equal(1, draft.LineCount);
        }

        [Fact]
        public void Clear_RemovesAllLines()
        {
            var draft = new OrderDraft();
            draft.AddLine(Paracetamol, 1);

            draft.Clear();

            Assert.Equal(0, draft.LineCount);
        }
    }
}
