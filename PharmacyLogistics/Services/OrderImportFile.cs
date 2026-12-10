using System.Text.Json.Serialization;

namespace PharmacyLogistics.Services
{
    /// <summary>
    /// Contenido del archivo JSON de importación de pedidos. Los nombres de las propiedades del archivo están en
    /// español porque el archivo lo escriben y leen personas.
    /// </summary>
    public sealed class OrderImportFile
    {
        [JsonPropertyName("pedidos")]
        public OrderImportRecord[] Orders { get; set; } = [];
    }
}
