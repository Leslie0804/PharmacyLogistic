using System.Text.Json.Serialization;

namespace PharmacyLogistics.Services
{
    /// <summary>Un renglón tal como viene en el archivo JSON: clave del medicamento y cantidad.</summary>
    public sealed class OrderLineImportRecord
    {
        /// <summary>Clave del medicamento (ej.: "MED-0012").</summary>
        [JsonPropertyName("medicamento")]
        public string MedicineCode { get; set; } = string.Empty;

        [JsonPropertyName("cantidad")]
        public int Quantity { get; set; }
    }
}
