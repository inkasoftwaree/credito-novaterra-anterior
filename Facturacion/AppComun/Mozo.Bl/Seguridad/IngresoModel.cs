using System.Text.Json.Serialization;

using static Mozo.Comun.Helper.Global.Glo;

namespace Mozo.Model.Seguridad;

[Serializable]
public class IngresoModel : BaseModel
{
    [BasicAttr][JsonPropertyName("CoIngreso")] public int? CoIngreso { get; set; }
    [BasicAttr][JsonPropertyName("CoPermiso")] public int? CoPermiso { get; set; }
    [BasicAttr][JsonPropertyName("CoPersona")] public int? CoPersona { get; set; }
    [JsonPropertyName("FeUtcIngreso")] public long? FeUtcIngreso { get; set; }
    [JsonPropertyName("FeUtcSalida")] public long? FeUtcSalida { get; set; }
    [JsonPropertyName("NoIp")] public string NoIp { get; set; }
    [JsonPropertyName("NoRefreshToken")] public string NoRefreshToken { get; set; }
}