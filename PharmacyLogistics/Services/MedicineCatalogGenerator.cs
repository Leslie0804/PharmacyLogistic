using PharmacyLogistics.Domain;

namespace PharmacyLogistics.Services
{
    /// <summary>
    /// Genera el catálogo de ejemplo: 55 medicamentos con nombres genéricos (sin marcas comerciales),
    /// exactamente 35 de ambiente, 15 refrigerados y 5 controlados, con 1 a 3 lotes (algunos ya caducados).
    /// </summary>
    /// <remarks>
    /// Hay un solo medicamento por nombre genérico (sin presentaciones repetidas), así que la cantidad de
    /// cada tipo es exactamente la cantidad de nombres. Las caducidades se calculan desde una fecha de
    /// referencia fija, nunca desde la fecha actual, para que el catálogo sea reproducible.
    /// </remarks>
    public sealed class MedicineCatalogGenerator
    {
        private const double ExpiredBatchProbability = 0.15;
        private const int MaxDaysExpired = 90;

        private static readonly MedicineProfile AmbientProfile = new()
        {
            StorageType = StorageType.Ambient,
            GenericNames =
            [
                "Paracetamol", "Ibuprofeno", "Naproxeno", "Diclofenaco", "Ketorolaco", "Ácido acetilsalicílico",
                "Amoxicilina", "Ampicilina", "Azitromicina", "Claritromicina", "Ciprofloxacino", "Levofloxacino",
                "Metronidazol", "Fluconazol", "Albendazol", "Nitrofurantoína", "Metformina", "Glibenclamida",
                "Losartán", "Enalapril", "Captopril", "Amlodipino", "Metoprolol", "Atenolol", "Hidroclorotiazida",
                "Furosemida", "Atorvastatina", "Simvastatina", "Omeprazol", "Pantoprazol", "Loratadina",
                "Cetirizina", "Ambroxol", "Levotiroxina", "Prednisona"
            ],
            MinWeightKg = 0.05,
            MaxWeightKg = 0.5,
            MinPrice = 20,
            MaxPrice = 400
        };

        private static readonly MedicineProfile RefrigeratedProfile = new()
        {
            StorageType = StorageType.Refrigerated,
            GenericNames =
            [
                "Insulina glargina", "Insulina humana NPH", "Insulina humana regular", "Insulina lispro",
                "Insulina aspart", "Liraglutida", "Epoetina alfa", "Filgrastim", "Somatropina", "Teriparatida",
                "Adalimumab", "Etanercept", "Vacuna contra influenza", "Vacuna contra hepatitis B", "Latanoprost"
            ],
            MinWeightKg = 0.1,
            MaxWeightKg = 0.8,
            MinPrice = 300,
            MaxPrice = 3500
        };

        private static readonly MedicineProfile ControlledProfile = new()
        {
            StorageType = StorageType.Controlled,
            GenericNames = ["Morfina", "Fentanilo", "Metilfenidato", "Clonazepam", "Diazepam"],
            MinWeightKg = 0.05,
            MaxWeightKg = 0.3,
            MinPrice = 80,
            MaxPrice = 900
        };

        private readonly Random random;
        private readonly DateOnly referenceDate;

        /// <summary>Crea el generador; las caducidades se calculan desde la fecha de referencia. Tiempo O(1).</summary>
        /// <exception cref="ArgumentNullException">Si la fuente aleatoria es nula.</exception>
        public MedicineCatalogGenerator(Random random, DateOnly referenceDate)
        {
            this.random = random ?? throw new ArgumentNullException(
                nameof(random), "El generador del catálogo necesita una fuente de números aleatorios.");
            this.referenceDate = referenceDate;
        }

        /// <summary>Total de medicamentos que produce el catálogo.</summary>
        public static int CatalogSize =>
            AmbientProfile.MedicineCount + RefrigeratedProfile.MedicineCount + ControlledProfile.MedicineCount;

        /// <summary>Crea los 55 medicamentos con sus lotes. Tiempo O(m), espacio O(m), m = medicamentos.</summary>
        public Medicine[] CreateCatalog()
        {
            var catalog = new Medicine[CatalogSize];
            int next = 0;
            next = AddMedicines(catalog, next, AmbientProfile);
            next = AddMedicines(catalog, next, RefrigeratedProfile);
            AddMedicines(catalog, next, ControlledProfile);
            return catalog;
        }

        // Llena el catálogo desde la posición "next" y devuelve la siguiente posición libre.
        private int AddMedicines(Medicine[] catalog, int next, MedicineProfile profile)
        {
            foreach (string genericName in profile.GenericNames)
            {
                catalog[next] = CreateMedicine(next + 1, genericName, profile);
                next++;
            }

            return next;
        }

        private Medicine CreateMedicine(int number, string name, MedicineProfile profile)
        {
            var medicine = new Medicine
            {
                Code = $"MED-{number:0000}",
                GenericName = name,
                StorageType = profile.StorageType,
                WeightKg = Math.Round(NextInRange(profile.MinWeightKg, profile.MaxWeightKg), 2),
                Price = Math.Round((decimal)NextInRange(profile.MinPrice, profile.MaxPrice), 2)
            };
            AddBatches(medicine, number);
            return medicine;
        }

        private void AddBatches(Medicine medicine, int number)
        {
            int batchCount = random.Next(1, 4);
            for (int batch = 1; batch <= batchCount; batch++)
            {
                DateOnly expiration = NextExpirationDate();
                medicine.AddBatch(new Batch($"L{number:0000}-{batch}", expiration, random.Next(10, 501)));
            }
        }

        // [SUPUESTO] Una parte de los lotes ya caducó en la fecha de referencia: sirven para demostrar que el
        // surtido FEFO no los toma. Los demás caducan entre 60 días y 3 años después.
        private DateOnly NextExpirationDate()
        {
            if (random.NextDouble() < ExpiredBatchProbability)
            {
                return referenceDate.AddDays(-random.Next(1, MaxDaysExpired + 1));
            }

            return referenceDate.AddDays(random.Next(60, 1096));
        }

        private double NextInRange(double minimum, double maximum)
        {
            return minimum + random.NextDouble() * (maximum - minimum);
        }

        /// <summary>Parámetros con los que se generan los medicamentos de un tipo de almacenamiento.</summary>
        private sealed class MedicineProfile
        {
            public required StorageType StorageType { get; init; }

            public required string[] GenericNames { get; init; }

            public required double MinWeightKg { get; init; }

            public required double MaxWeightKg { get; init; }

            public required double MinPrice { get; init; }

            public required double MaxPrice { get; init; }

            public int MedicineCount => GenericNames.Length;
        }
    }
}
