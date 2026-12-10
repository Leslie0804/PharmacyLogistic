using System.Text.Json.Serialization;

namespace PharmacyLogistics.Services
{
    /// <summary>Un pedido tal como viene en el archivo JSON: farmacia, nivel de servicio, guía y renglones.</summary>
    public sealed class OrderImportRecord
    {
        /// <summary>Id de la farmacia que hace el pedido (ej.: "FAR-07").</summary>
        [JsonPropertyName("farmacia")]
        public string PharmacyId { get; set; } = string.Empty;

        /// <summary>"Estandar" o "Express" (sin distinguir mayúsculas ni acentos en la "a").</summary>
        [JsonPropertyName("nivelServicio")]
        public string ServiceLevel { get; set; } = string.Empty;

        /// <summary>Número de guía del paquete (ej.: "PL-900001"); no debe repetirse.</summary>
        [JsonPropertyName("guia")]
        public string TrackingNumber { get; set; } = string.Empty;

        [JsonPropertyName("renglones")]
        public OrderLineImportRecord[] Lines { get; set; } = [];
    }
}
