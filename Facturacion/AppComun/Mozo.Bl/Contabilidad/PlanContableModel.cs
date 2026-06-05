using System.Text.Json.Serialization;

using static Mozo.Comun.Helper.Global.Glo;

///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	01/10/2021	Created
///</history>
namespace Mozo.Model.Contabilidad;

[Serializable]
public class PlanContableModel : BaseModel
{
    [BasicAttr]
    [JsonPropertyName("CoPlanContable")]
    public int? CoPlanContable { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoElemento")]
    public int? CoElemento { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoCuenta")]
    public string CoCuenta { get; set; }

    [BasicAttr]
    [JsonPropertyName("NoCuenta")]
    public string NoCuenta { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoTipoCuenta")]
    public int? CoTipoCuenta { get; set; }
}