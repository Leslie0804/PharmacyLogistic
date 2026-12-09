using PharmacyLogistics.Domain;
using PharmacyLogistics.Services;
using PharmacyLogistics.Tests.Domain;

namespace PharmacyLogistics.Tests.Services
{
    /// <summary>Escenarios pequeños y controlados para probar el despacho (no usan el generador de ejemplo).</summary>
    internal static class DispatchTestScenario
    {
        public static readonly DistributionNode Pharmacy = TestEntities.CreatePharmacy();

        /// <summary>Pedido de un renglón de 1 kg; su id se deriva del orden de llegada (PED-0001, …).</summary>
        public static Order CreateOrder(long arrival, ServiceLevel serviceLevel, StorageType storageType)
        {
            var order = new Order
            {
                Id = $"PED-{arrival:0000}",
                Pharmacy = Pharmacy,
                ServiceLevel = serviceLevel,
                ArrivalSequence = arrival
            };
            order.AddLine(new OrderLine(TestEntities.CreateMedicine($"MED-{arrival}", storageType, 1.0), 1));
            return order;
        }

        /// <summary>Escenario con los pedidos y la flota dados; crea un paquete PL-00000n por pedido.</summary>
        public static SampleScenario Create(Order[] orders, Vehicle[] vehicles)
        {
            var packages = new Package[orders.Length];
            for (int i = 0; i < orders.Length; i++)
            {
                packages[i] = new Package($"PL-{i + 1:000000}", orders[i]);
            }

            return new SampleScenario
            {
                Nodes = [Pharmacy],
                Edges = [],
                Medicines = [],
                Orders = orders,
                Packages = packages,
                Vehicles = vehicles
            };
        }

        /// <summary>Flota de un vehículo estándar (PHL-101) y uno refrigerado (PHL-102), de 100 kg cada uno.</summary>
        public static Vehicle[] CreateMixedFleet()
        {
            return [Vehicle.CreateStandard("PHL-101", 100), Vehicle.CreateRefrigerated("PHL-102", 100)];
        }

        public static OrderDraft CreateDraft(StorageType storageType)
        {
            var draft = new OrderDraft();
            draft.AddLine(TestEntities.CreateStockedMedicine("MED-NEW", storageType), 1);
            return draft;
        }
    }
}
