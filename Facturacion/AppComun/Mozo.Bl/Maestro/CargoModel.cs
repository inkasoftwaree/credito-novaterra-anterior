using System.Text.Json.Serialization;

using static Mozo.Comun.Helper.Global.Glo;

///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	27/04/2022	Created
///</history>
namespace Mozo.Model.Maestro;

[Serializable]
public class CargoModel : BaseModel
{
    [BasicAttr]
    [JsonPropertyName("CoCargo")]
    public int? CoCargo { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoEntidad")]
    public int? CoEntidad { get; set; }

    [BasicAttr]
    [JsonPropertyName("NoCargo")]
    public string NoCargo { get; set; }

    [BasicAttr]
    [JsonPropertyName("NoSigla")]
    public string NoSigla { get; set; }
}