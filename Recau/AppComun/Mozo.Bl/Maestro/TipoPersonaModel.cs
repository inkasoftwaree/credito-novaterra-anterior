using System.Text.Json.Serialization;
using static Mozo.Comun.Helper.Global.Glo;

///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	18-04-2020	Created
///</history>
namespace Mozo.Model.Maestro;

[Serializable]
public class TipoPersonaModel : BaseModel
{
    [JsonPropertyName("FlDesabilitado")] public int? FlDesabilitado { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoModulo")]
    public int? CoModulo { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoPersona")]
    public int? CoPersona { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoTipoPersona")]
    public int? CoTipoPersona { get; set; }

    [JsonPropertyName("NoTipoPersona")] public string NoTipoPersona { get; set; }

    [JsonPropertyName("NoModuloDescripcion")]
    public string NoModuloDescripcion { get; set; }
}