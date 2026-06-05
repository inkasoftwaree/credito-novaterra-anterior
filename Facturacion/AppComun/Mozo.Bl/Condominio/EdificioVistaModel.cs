using System.Text.Json.Serialization;

namespace Mozo.Model.Condominio;

[Serializable]
public class EdificioVistaModel //: IVista
{
    [JsonPropertyName("TieneMontoPorDefecto")]
    public int? TieneMontoPorDefecto { get; set; } = null;

    [JsonPropertyName("TieneLecturaInicial")]
    public int? TieneLecturaInicial { get; set; } = null;
}