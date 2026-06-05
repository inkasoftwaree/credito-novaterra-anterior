using System.Text.Json.Serialization;

using static Mozo.Comun.Helper.Global.Glo;

///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[-]	09/04/2021	Created
///</history>
namespace Mozo.Model.Matricula;

[Serializable]
public class ProgramaPensionModel : BaseModel
{
    [BasicAttr]
    [JsonPropertyName("CoProgramaPension")]
    public int? CoProgramaPension { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoPrograma")]
    public int? CoPrograma { get; set; }

    [JsonPropertyName("SsMonto")] public decimal? SsMonto { get; set; }
    [JsonPropertyName("FeVencimiento")] public string FeVencimiento { get; set; }


    [BasicAttr]
    [JsonPropertyName("CoTipoPension")]
    public int? CoTipoPension { get; set; }

    [JsonPropertyName("NoTipoPension")] public string NoTipoPension { get; set; }

    [JsonPropertyName("NuOrdenTipoPension")]
    public int? NuOrdenTipoPension { get; set; }

    [BasicAttr]
    [JsonPropertyName("FlPago")]
    public int? FlPago { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoMatricula")]
    public int? CoMatricula { get; set; }
}