using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using PharmacyLogistics.DataStructures;
using PharmacyLogistics.Domain;

namespace PharmacyLogistics.Services
{
    /// <summary>
    /// Catálogo de medicamentos con dos índices sincronizados sobre los mismos objetos:
    /// un ABB por nombre genérico (listado alfabético, RF-11) y una tabla hash por clave (búsqueda O(1), RF-12).
    /// Espacio O(m), m = medicamentos (dos nodos de índice por medicamento).
    /// </summary>
    /// <remarks>
    /// Invariante: un medicamento está en el ABB si y solo si está en la tabla hash. Por eso el alta valida todo
    /// antes de insertar en cualquiera de los dos índices, y la baja quita de ambos.
    /// </remarks>
    public sealed class MedicineCatalog
    {
        /// <summary>Semilla del barajado inicial; fija para que el árbol sea el mismo en cada ejecución.</summary>
        public const int ShuffleSeed = 2026;

        private const string CodePrefix = "MED-";

        // Orden alfabético en español sin distinguir mayúsculas ("ácido" junto a "Acetato", no después de la "Z").
        private static readonly StringComparer NameComparer =
            StringComparer.Create(CultureInfo.GetCultureInfo("es-MX"), CompareOptions.IgnoreCase);

        private readonly ISearchTree<string, Medicine> byName = new BinarySearchTree<string, Medicine>(NameComparer);
        private readonly IHashTable<string, Medicine> byCode =
            new ChainedHashTable<string, Medicine>(new PolynomialStringHash());

        private readonly DateOnly referenceDate;
        private int nextCodeNumber;

        /// <summary>
        /// Carga el catálogo insertando los medicamentos en orden barajado (Fisher–Yates) para que el ABB no
        /// degenere: los códigos llegan ordenados. Tiempo O(m log m) promedio, espacio O(m).
        /// </summary>
        /// <exception cref="ArgumentNullException">Si el arreglo es nulo.</exception>
        /// <exception cref="DuplicateKeyException">Si hay claves o nombres repetidos.</exception>
        public MedicineCatalog(Medicine[] medicines, DateOnly referenceDate)
        {
            if (medicines is null)
            {
                throw new ArgumentNullException(nameof(medicines), "El catálogo necesita un arreglo de medicamentos.");
            }

            this.referenceDate = referenceDate;
            foreach (Medicine medicine in Shuffle(medicines))
            {
                Index(medicine);
            }

            nextCodeNumber = FindHighestCodeNumber(medicines) + 1;
        }

        public int Count => byCode.Count;

        /// <summary>Fecha de referencia: decide qué lotes están caducados y el estado de existencia.</summary>
        public DateOnly ReferenceDate => referenceDate;

        /// <summary>Altura del ABB por nombre. Tiempo O(m), espacio O(h).</summary>
        public int TreeHeight => byName.Height;

        /// <summary>Número de cubetas de la tabla hash por clave. Tiempo O(1), espacio O(1).</summary>
        public int HashCapacity => byCode.Capacity;

        /// <summary>
        /// Da de alta un medicamento con clave automática (MED-0301, …) y su primer lote.
        /// Tiempo O(h + k), espacio O(1), h = altura del ABB, k = longitud de la clave.
        /// </summary>
        /// <exception cref="CatalogException">Si el nombre ya existe o la caducidad no es válida.</exception>
        /// <exception cref="DomainValidationException">
        /// Si algún dato del medicamento o del lote no es válido.
        /// </exception>
        public Medicine Register(MedicineRegistration registration)
        {
            EnsureCanRegister(registration);
            Medicine medicine = CreateMedicine(registration);
            Index(medicine);
            nextCodeNumber++;
            return medicine;
        }

        /// <summary>Da de baja el medicamento de ambos índices. Tiempo O(h + k), espacio O(1).</summary>
        /// <exception cref="CatalogException">Si la clave no existe.</exception>
        public Medicine Remove(string code)
        {
            Medicine medicine = FindByCode(code);
            byName.Remove(medicine.GenericName);
            byCode.Remove(medicine.Code);
            return medicine;
        }

        /// <summary>
        /// Busca por clave (sin distinguir mayúsculas ni espacios). Tiempo O(k) promedio, espacio O(1).
        /// </summary>
        /// <exception cref="CatalogException">Si la clave no existe.</exception>
        public Medicine FindByCode(string code)
        {
            if (!TryFindByCode(code, out Medicine? medicine))
            {
                throw new CatalogException("buscar el medicamento", $"no existe la clave '{code}' en el catálogo");
            }

            return medicine;
        }

        /// <summary>Intenta buscar por clave. Tiempo O(k) promedio, espacio O(1).</summary>
        public bool TryFindByCode(string code, [MaybeNullWhen(false)] out Medicine medicine)
        {
            medicine = null;
            return !string.IsNullOrWhiteSpace(code) && byCode.TryGet(code.Trim().ToUpperInvariant(), out medicine);
        }

        /// <summary>Medicamentos en orden alfabético (recorrido in-order del ABB). Tiempo O(m), espacio O(m).</summary>
        public Medicine[] GetAlphabetical() => byName.ToInOrderArray();

        private void Index(Medicine medicine)
        {
            byName.Insert(medicine.GenericName, medicine);
            byCode.Add(medicine.Code, medicine);
        }

        private void EnsureCanRegister(MedicineRegistration registration)
        {
            const string Operation = "dar de alta el medicamento";
            if (registration is null)
            {
                throw new ArgumentNullException(nameof(registration), "El alta necesita los datos del medicamento.");
            }

            if (!string.IsNullOrWhiteSpace(registration.GenericName) && byName.TryFind(registration.GenericName, out _))
            {
                throw new CatalogException(Operation, $"ya existe un medicamento llamado '{registration.GenericName}'");
            }

            if (registration.BatchExpirationDate <= referenceDate)
            {
                throw new CatalogException(
                    Operation, $"la caducidad del lote debe ser posterior al {referenceDate:dd/MM/yyyy}");
            }
        }

        private Medicine CreateMedicine(MedicineRegistration registration)
        {
            var medicine = new Medicine
            {
                Code = $"{CodePrefix}{nextCodeNumber:0000}",
                GenericName = registration.GenericName,
                StorageType = registration.StorageType,
                WeightKg = registration.WeightKg,
                Price = registration.Price
            };
            medicine.AddBatch(new Batch(
                $"L{nextCodeNumber:0000}-1", registration.BatchExpirationDate, registration.BatchQuantity));
            return medicine;
        }

        // Fisher–Yates: recorre de atrás hacia adelante e intercambia cada posición con una elegida al azar
        // entre las que faltan. Cada permutación es igual de probable. Tiempo O(m), espacio O(m) (copia).
        private static Medicine[] Shuffle(Medicine[] medicines)
        {
            var shuffled = (Medicine[])medicines.Clone();
            var random = new Random(ShuffleSeed);
            for (int last = shuffled.Length - 1; last > 0; last--)
            {
                int chosen = random.Next(last + 1);
                (shuffled[last], shuffled[chosen]) = (shuffled[chosen], shuffled[last]);
            }

            return shuffled;
        }

        private static int FindHighestCodeNumber(Medicine[] medicines)
        {
            int highest = 0;
            foreach (Medicine medicine in medicines)
            {
                if (medicine.Code.StartsWith(CodePrefix, StringComparison.Ordinal)
                    && int.TryParse(medicine.Code.AsSpan(CodePrefix.Length), out int number))
                {
                    highest = Math.Max(highest, number);
                }
            }

            return highest;
        }
    }
}
