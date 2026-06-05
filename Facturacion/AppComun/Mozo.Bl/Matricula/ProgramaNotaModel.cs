using System.Text.Json.Serialization;

using static Mozo.Comun.Helper.Global.Glo;

///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[-]	25/03/2021	Created
///</history>
namespace Mozo.Model.Matricula;

[Serializable]
public class ProgramaNotaModel : BaseModel
{
    //private string BgColor = new[] { "a", "b", "c" };
    private string[] BgColorArray =
    {
        "bg-primary text-white",
        "bg-secondary",
        "bg-success text-white",
        "bg-danger text-white",
        "bg-warning text-white",
        "bg-info text-white",
        "bg-light text-dark",
        "bg-dark text-white",
        "bg-gray-100 text-dark-50",
        "bg-gray-200 text-dark-50",
        "bg-gray-300 text-dark-50"
    };

    [BasicAttr]
    [JsonPropertyName("CoProgramaNota")]
    public int? CoProgramaNota { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoTipoNota")]
    public int? CoTipoNota { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoPrograma")]
    public int? CoPrograma { get; set; }

    [JsonPropertyName("PqPeso")] public decimal? PqPeso { get; set; }
    [JsonPropertyName("NoTipoNota")] public string NoTipoNota { get; set; }

    [JsonPropertyName("NoTipoNotaSigla")] public string NoTipoNotaSigla { get; set; }
    [JsonPropertyName("NuOrdenTipoNota")] public int? NuOrdenTipoNota { get; set; }


    [JsonPropertyName("TxDescripcion")] public string TxDescripcion { get; set; }
    [JsonPropertyName("NuNota")] public int? NuNota { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoMatriculaNota")]
    public int? CoMatriculaNota { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoMatricula")]
    public int? CoMatricula { get; set; }

    public string BgColor(int IndexBgColor)
    {
        return BgColorArray[IndexBgColor];
    }
}