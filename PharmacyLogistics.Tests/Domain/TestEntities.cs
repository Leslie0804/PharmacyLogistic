using PharmacyLogistics.Domain;

namespace PharmacyLogistics.Tests.Domain
{
    /// <summary>Fábrica de entidades válidas y pequeñas para las pruebas del dominio.</summary>
    internal static class TestEntities
    {
        public static DistributionNode CreateNode(string id, NodeType nodeType)
        {
            return new DistributionNode
            {
                Id = id,
                Name = $"Nodo {id}",
                NodeType = nodeType,
                PostalCode = "58000",
                X = 10,
                Y = 20
            };
        }

        public static DistributionNode CreatePharmacy(string id = "FAR-01")
        {
            return CreateNode(id, NodeType.Pharmacy);
        }

        /// <summary>Medicamento con un lote vigente (caduca en 2030) con la cantidad dada.</summary>
        public static Medicine CreateStockedMedicine(string code, StorageType storageType, int quantity = 100)
        {
            Medicine medicine = CreateMedicine(code, storageType, 1.0);
            medicine.AddBatch(new Batch($"L-{code}", new DateOnly(2030, 1, 1), quantity));
            return medicine;
        }

        public static Medicine CreateMedicine(string code, StorageType storageType, double weightKg = 0.5)
        {
            return new Medicine
            {
                Code = code,
                GenericName = $"Medicamento {code}",
                StorageType = storageType,
                WeightKg = weightKg,
                Price = 100m
            };
        }

        public static Order CreateOrder(ServiceLevel serviceLevel, params StorageType[] lineStorageTypes)
        {
            var order = new Order
            {
                Id = "PED-01",
                Pharmacy = CreatePharmacy(),
                ServiceLevel = serviceLevel,
                ArrivalSequence = 1
            };
            for (int i = 0; i < lineStorageTypes.Length; i++)
            {
                order.AddLine(new OrderLine(CreateMedicine($"MED-{i}", lineStorageTypes[i]), 1));
            }

            return order;
        }

        public static Package CreatePackage(string trackingNumber, double weightKg, StorageType storageType)
        {
            var order = new Order
            {
                Id = $"PED-{trackingNumber}",
                Pharmacy = CreatePharmacy(),
                ServiceLevel = ServiceLevel.Standard,
                ArrivalSequence = 1
            };
            order.AddLine(new OrderLine(CreateMedicine("MED-X", storageType, weightKg), 1));
            return new Package(trackingNumber, order);
        }
    }
}
