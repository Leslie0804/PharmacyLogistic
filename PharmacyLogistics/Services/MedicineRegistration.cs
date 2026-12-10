using PharmacyLogistics.Domain;

namespace PharmacyLogistics.Services
{
    /// <summary>
    /// Datos capturados para dar de alta un medicamento con su primer lote. Agrupa los parámetros del alta para
    /// no pasar más de tres argumentos; las reglas de cada dato las valida el dominio al crear el medicamento.
    /// </summary>
    public sealed class MedicineRegistration
    {
        public required string GenericName { get; init; }

        public required StorageType StorageType { get; init; }

        public required double WeightKg { get; init; }

        public required decimal Price { get; init; }

        /// <summary>Caducidad del primer lote; debe ser posterior a la fecha de referencia del catálogo.</summary>
        public required DateOnly BatchExpirationDate { get; init; }

        public required int BatchQuantity { get; init; }
    }
}
