using System.Diagnostics.CodeAnalysis;
using PharmacyLogistics.DataStructures;

namespace PharmacyLogistics.Domain
{
    /// <summary>
    /// Medicamento del catálogo con sus lotes. Los lotes se guardan en una secuencia enlazada propia
    /// (memoria dinámica): cada alta crea un nodo y cada baja lo libera.
    /// </summary>
    public sealed class Medicine
    {
        private readonly LinkedSequence<Batch> batches = new();

        public required string Code
        {
            get;
            init => field = DomainRules.RequireText(value, "clave del medicamento");
        }

        public required string GenericName
        {
            get;
            init => field = DomainRules.RequireText(value, "nombre genérico del medicamento");
        }

        public required StorageType StorageType
        {
            get;
            init => field = DomainRules.RequireDefined(value, "tipo de almacenamiento");
        }

        public required double WeightKg
        {
            get;
            init => field = DomainRules.RequirePositive(value, "peso del medicamento");
        }

        public required decimal Price
        {
            get;
            init => field = DomainRules.RequirePositive(value, "precio del medicamento");
        }

        /// <summary>Número de lotes registrados. Tiempo O(1), espacio O(1).</summary>
        public int BatchCount => batches.Count;

        /// <summary>Existencia total sumando todos los lotes. Tiempo O(b), espacio O(b), b = lotes.</summary>
        public int TotalStock
        {
            get
            {
                int total = 0;
                foreach (Batch batch in batches.ToArray())
                {
                    total += batch.Quantity;
                }

                return total;
            }
        }

        private string BatchesSubject => $"lotes del medicamento {Code}";

        /// <summary>Registra un lote nuevo. Tiempo O(b), espacio O(1).</summary>
        /// <exception cref="DomainValidationException">Si el lote es nulo o su número ya existe.</exception>
        public void AddBatch(Batch batch)
        {
            DomainRules.RequireNotNull(batch, "lote");
            if (TryFindBatch(batch.BatchNumber, out _))
            {
                throw new DomainValidationException(BatchesSubject, $"ya existe el lote {batch.BatchNumber}");
            }

            batches.Add(batch);
        }

        /// <summary>Da de baja un lote por su número. Tiempo O(b), espacio O(1).</summary>
        /// <exception cref="DomainValidationException">Si el lote no existe.</exception>
        public void RemoveBatch(string batchNumber)
        {
            if (!TryFindBatch(batchNumber, out Batch? batch))
            {
                throw new DomainValidationException(BatchesSubject, $"no existe el lote {batchNumber}");
            }

            batches.Remove(batch);
        }

        /// <summary>Copia de los lotes en orden de alta. Tiempo O(b), espacio O(b).</summary>
        public Batch[] GetBatches() => batches.ToArray();

        /// <summary>
        /// Existencia que se puede surtir en la fecha dada: suma de los lotes vigentes (sin caducar).
        /// Tiempo O(b), espacio O(b).
        /// </summary>
        public int AvailableStockOn(DateOnly date)
        {
            int total = 0;
            foreach (Batch batch in batches.ToArray())
            {
                total += batch.IsExpiredOn(date) ? 0 : batch.Quantity;
            }

            return total;
        }

        /// <summary>Disponible si queda existencia vigente; si no, Agotado. Tiempo O(b), espacio O(b).</summary>
        public MedicineStatus StatusOn(DateOnly date) =>
            AvailableStockOn(date) > 0 ? MedicineStatus.Available : MedicineStatus.OutOfStock;

        /// <summary>
        /// Lotes que se pueden surtir en la fecha dada, en orden FEFO (First Expired, First Out): primero el que
        /// caduca antes. Excluye los caducados y los que ya no tienen unidades. Tiempo O(b²) por la inserción
        /// ordenada (un medicamento tiene pocos lotes), espacio O(b).
        /// </summary>
        public Batch[] GetBatchesInFefoOrder(DateOnly date)
        {
            Batch[] all = batches.ToArray();
            var ordered = new Batch[all.Length];
            int count = 0;
            foreach (Batch batch in all)
            {
                if (!batch.IsExpiredOn(date) && batch.Quantity > 0)
                {
                    InsertByExpiration(ordered, count++, batch);
                }
            }

            return ordered[..count];
        }

        // Inserción ordenada: recorre hacia la izquierda los lotes que caducan después del nuevo y lo coloca en su
        // lugar. Con caducidades iguales conserva el orden de alta (estable).
        private static void InsertByExpiration(Batch[] ordered, int count, Batch batch)
        {
            int position = count;
            while (position > 0 && ordered[position - 1].ExpirationDate > batch.ExpirationDate)
            {
                ordered[position] = ordered[position - 1];
                position--;
            }

            ordered[position] = batch;
        }

        private bool TryFindBatch(string batchNumber, [MaybeNullWhen(false)] out Batch batch)
        {
            return batches.TryFind(candidate => candidate.BatchNumber == batchNumber, out batch);
        }
    }
}
