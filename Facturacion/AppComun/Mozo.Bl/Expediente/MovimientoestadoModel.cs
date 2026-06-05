using System.Text.Json.Serialization;

using static Mozo.Comun.Helper.Global.Glo;

///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	10-04-2020	Created
///</history>
namespace Mozo.Model.Expediente;

[Serializable]
public class MovimientoEstadoModel : BaseModel
{
    [BasicAttr]
    [JsonPropertyName("CoExpediente")]
    public int? CoExpediente { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoMovimientoEstado")]
    public int? CoMovimientoEstado { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoEstadoAnterior")]
    public int? CoEstadoAnterior { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoEstadoActual")]
    public int? CoEstadoActual { get; set; }

    [JsonPropertyName("FeMovimientoEstado")]
    public string FeMovimientoEstado { get; set; }

    [JsonPropertyName("NoEstadoAnterior")] public string NoEstadoAnterior { get; set; }

    [JsonPropertyName("NoEstadoActual")] public string NoEstadoActual { get; set; }
}