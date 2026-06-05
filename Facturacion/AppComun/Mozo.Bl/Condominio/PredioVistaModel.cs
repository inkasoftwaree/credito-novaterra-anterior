using System.Text.Json.Serialization;

namespace Mozo.Model.Condominio;

[Serializable]
public class PredioVistaModel //: IVista
{
    [JsonPropertyName("TieneServicioPadre")]
    public int? TieneServicioPadre { get; set; } = null;

    [JsonPropertyName("TieneLecturaInicial")]
    public int? TieneLecturaInicial { get; set; } = null;

    [JsonPropertyName("TieneMontoPorDefecto")]
    public int? TieneMontoPorDefecto { get; set; } = null;
}