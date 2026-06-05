using System.Text.Json.Serialization;

namespace Mozo.Model.Condominio;

[Serializable]
public class EdificioProcesoModel
{
    [JsonPropertyName("EditaMonto")] public int? EditaMonto { get; set; } = null;

    [JsonPropertyName("IngresaLecturaActual")]
    public int? IngresaLecturaActual { get; set; } = null;
}