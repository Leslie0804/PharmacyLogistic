using System.Text.Json.Serialization;

namespace PharmacyLogistics.Services
{
    /// <summary>Un pedido despachado tal como se exporta al archivo JSON.</summary>
    public sealed class DispatchedShipmentRecord
    {
        [JsonPropertyName("pedido")]
        public string OrderId { get; set; } = string.Empty;

        [JsonPropertyName("guia")]
        public string TrackingNumber { get; set; } = string.Empty;

        [JsonPropertyName("farmacia")]
        public string Pharmacy { get; set; } = string.Empty;

        [JsonPropertyName("vehiculo")]
        public string Vehicle { get; set; } = string.Empty;

        [JsonPropertyName("estado")]
        public string Status { get; set; } = string.Empty;

        [JsonPropertyName("pesoKg")]
        public double WeightKg { get; set; }
    }
}
