using System.Text.Json.Serialization;

using static Mozo.Comun.Helper.Global.Glo;

///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[-]	18/03/2021	Created
///</history>
namespace Mozo.Model.Matricula;

[Serializable]
public class ProgramaHorarioModel : BaseModel
{
    [BasicAttr]
    [JsonPropertyName("CoProgramaHorario")]
    public int? CoProgramaHorario { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoPrograma")]
    public int? CoPrograma { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoTipoHorario")]
    public int? CoTipoHorario { get; set; }

    [JsonPropertyName("NoTipoHorario")] public string NoTipoHorario { get; set; }

    [JsonPropertyName("NuOrdenTipoHorario")]
    public int? NuOrdenTipoHorario { get; set; }

    [JsonPropertyName("FeInicio")] public string FeInicio { get; set; }
    [JsonPropertyName("HoFinal")] public string HoFinal { get; set; }
    [JsonPropertyName("NoHorario")] public string NoHorario { get; set; }
}