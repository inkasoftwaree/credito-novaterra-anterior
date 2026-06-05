using System.Text.Json.Serialization;

using static Mozo.Comun.Helper.Global.Glo;

///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	15-04-2020	Created
///</history>
namespace Mozo.Model.Empresa;

[Serializable]
public class PreguntaModel : BaseModel
{
    [BasicAttr]
    [JsonPropertyName("NuOrden")]
    public int? NuOrden { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoPregunta")]
    public int? CoPregunta { get; set; }

    [JsonPropertyName("NoPregunta")] public string NoPregunta { get; set; }
    [JsonPropertyName("NoRespuesta")] public string NoRespuesta { get; set; }
}