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
public class ParteModel : BaseModel
{
    [BasicAttr]
    [JsonPropertyName("CoExpediente")]
    public int? CoExpediente { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoParte")]
    public int? CoParte { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoTipoParte")]
    public int? CoTipoParte { get; set; }

    [BasicAttr]
    [JsonPropertyName("NuOrden")]
    public int? NuOrden { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoPersona")]
    public int? CoPersona { get; set; }

    [JsonPropertyName("NoTipoParte")] public string NoTipoParte { get; set; }

    [JsonPropertyName("NoParte")] public string NoParte { get; set; }
}