using System.Text.Json.Serialization;

namespace Mozo.Model.Condominio;

[Serializable]
public class PredioProcesoModel
{
    [JsonPropertyName("IngresaLecturaActual")]
    public int? IngresaLecturaActual { get; set; } = null;

    [JsonPropertyName("EditaMonto")] public int? EditaMonto { get; set; } = null;

    [JsonPropertyName("RecalculoMontoPorCambioLecturaActual")]
    public int? RecalculoMontoPorCambioLecturaActual { get; set; } =
        null; // Recalcula el monto de todos los servicios del mismo tipo
}