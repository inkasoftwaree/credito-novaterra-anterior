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
public class ProgramaModel : BaseModel
{
    [BasicAttr]
    [JsonPropertyName("CoPaquetePrograma")]
    public int? CoPaquetePrograma { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoPaquete")]
    public int? CoPaquete { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoMatricula")]
    public int? CoMatricula { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoPrograma")]
    public int? CoPrograma { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoProfesor")]
    public int? CoProfesor { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoCurso")]
    public int? CoCurso { get; set; }

    [BasicAttr]
    [JsonPropertyName("QtHora")]
    public int? QtHora { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoSede")]
    public int? CoSede { get; set; }

    [BasicAttr]
    [JsonPropertyName("QtMaxAlumno")]
    public int? QtMaxAlumno { get; set; }

    [JsonPropertyName("NuAula")] public string NuAula { get; set; }

    [JsonPropertyName("TxDescripcion")] public string TxDescripcion { get; set; }
    [JsonPropertyName("NoProfesor")] public string NoProfesor { get; set; }

    [JsonPropertyName("NoCurso")] public string NoCurso { get; set; }

    [JsonPropertyName("TxDescripcionCurso")]
    public string TxDescripcionCurso { get; set; }

    [JsonPropertyName("NoSede")] public string NoSede { get; set; }

    [JsonPropertyName("NoPrograma")] public string NoPrograma { get; set; }

    [JsonPropertyName("HorarioList")] public List<ProgramaHorarioModel> HorarioList { get; set; }


    [JsonPropertyName("NotaList")] public List<ProgramaNotaModel> NotaList { get; set; }

    [JsonPropertyName("PensionList")] public List<ProgramaPensionModel> PensionList { get; set; }
}