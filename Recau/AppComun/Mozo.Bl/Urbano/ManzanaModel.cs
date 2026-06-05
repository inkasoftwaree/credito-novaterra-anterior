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
public class ManzanaModel : BaseModel
{
    [BasicAttr]
    [JsonPropertyName("CoProyecto")]
    public int? CoProyecto { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoEtapa")]
    public int? CoEtapa { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoManzana")]
    public int? CoManzana { get; set; }

    [JsonPropertyName("NoManzana")] public string NoManzana { get; set; }
}