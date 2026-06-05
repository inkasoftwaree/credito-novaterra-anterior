using System.Text.Json.Serialization;
using static Mozo.Comun.Helper.Global.Glo;

///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	21/12/2021	Created
///</history>
namespace Mozo.Model.Urbano;

[Serializable]
public class EtapaCostoModel : BaseModel
{
    [BasicAttr]
    [JsonPropertyName("CoProyecto")]
    public int? CoProyecto { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoEtapa")]
    public int? CoEtapa { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoEtapaCosto")]
    public int? CoEtapaCosto { get; set; }

    [JsonPropertyName("NoCaracteristica")] public string NoCaracteristica { get; set; }
    [JsonPropertyName("SsCosto")] public decimal? SsCosto { get; set; }
    [JsonPropertyName("NoColor")] public string NoColor { get; set; }
}