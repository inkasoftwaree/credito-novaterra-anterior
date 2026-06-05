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
public class MatriculaProgramaModel : BaseModel
{
    [BasicAttr]
    [JsonPropertyName("CoMatriculaPrograma")]
    public int? CoMatriculaPrograma { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoMatricula")]
    public int? CoMatricula { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoPrograma")]
    public int? CoPrograma { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoCurso")]
    public int? CoCurso { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoPaquete")]
    public int? CoPaquete { get; set; }


    [JsonPropertyName("NuAula")] public string NuAula { get; set; }
    [JsonPropertyName("QtHora")] public int? QtHora { get; set; }
    [JsonPropertyName("QtMaxAlumno")] public int? QtMaxAlumno { get; set; }

    [JsonPropertyName("TxDescripcionPrograma")]
    public string TxDescripcionPrograma { get; set; }

    [JsonPropertyName("NoCurso")] public string NoCurso { get; set; }

    [JsonPropertyName("TxDescripcionCurso")]
    public string TxDescripcionCurso { get; set; }

    [JsonPropertyName("NoProfesor")] public string NoProfesor { get; set; }

    [JsonPropertyName("NoSede")] public string NoSede { get; set; }
}