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
public partial class TipoPersonaModel : BaseModel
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

    [JsonPropertyName("NoTipoPersona")] public string? NoTipoPersona { get; set; }

    [JsonPropertyName("NoModuloDescripcion")]
    public string? NoModuloDescripcion { get; set; }
}
public partial class TipoPersonaModel : BaseModel
{
    public bool CoEstReg2 { get; set; }
    //public bool CoEstReg2 {
    //    get {
    //    if (CoEstReg == 1) { return false; } else { return false; }

    //    }
    //         set {
    //        if (value == true) { CoEstReg = 1; } else { CoEstReg = 0; }

    //    } }
}