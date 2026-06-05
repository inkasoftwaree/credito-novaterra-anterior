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
public partial class MatriculaHorarioModel : BaseModel
{
    [BasicAttr]
    [JsonPropertyName("CoProgramaHorario")]
    public int? CoProgramaHorario { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoMatriculaHorario")]
    public int? CoMatriculaHorario { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoMatricula")]
    public int? CoMatricula { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoPrograma")]
    public int? CoPrograma { get; set; }


    [BasicAttr]
    [JsonPropertyName("CoPaquete")]
    public int? CoPaquete { get; set; }


    [JsonPropertyName("FlAsistio")] public int? FlAsistio { get; set; }

    [JsonPropertyName("NoAlumno")] public string NoAlumno { get; set; }

    [JsonPropertyName("NoTipoHorario")] public string NoTipoHorario { get; set; }

    [JsonPropertyName("NuOrdenTipoHorario")]
    public int? NuOrdenTipoHorario { get; set; }

    [JsonPropertyName("CoTipoHorario")] public int? CoTipoHorario { get; set; }
}

public partial class MatriculaHorarioModel
{
    [JsonPropertyName("NoPaquete")] public string NoPaquete { get; set; }
    [JsonPropertyName("NoPrograma")] public string NoPrograma { get; set; }
}