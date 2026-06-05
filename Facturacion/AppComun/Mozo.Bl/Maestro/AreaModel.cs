using System.Text.Json.Serialization;

using static Mozo.Comun.Helper.Global.Glo;

///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	26/04/2022	Created
///</history>
namespace Mozo.Model.Maestro;

[Serializable]
public class AreaModel : BaseModel
{
    [BasicAttr]
    [JsonPropertyName("CoArea")]
    public int? CoArea { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoEntidad")]
    public int? CoEntidad { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoAreaPadre")]
    public int? CoAreaPadre { get; set; }

    [BasicAttr]
    [JsonPropertyName("NoArea")]
    public string NoArea { get; set; }

    [BasicAttr]
    [JsonPropertyName("NoSigla")]
    public string NoSigla { get; set; }

    [JsonPropertyName("NoEntidad")] public string NoEntidad { get; set; }

    [JsonPropertyName("NoDireccion")] public string NoDireccion { get; set; }
}