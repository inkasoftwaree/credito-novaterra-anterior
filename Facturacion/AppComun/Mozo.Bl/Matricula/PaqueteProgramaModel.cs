using System.Text.Json.Serialization;

using static Mozo.Comun.Helper.Global.Glo;

///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[-]	19/03/2021	Created
///</history>
namespace Mozo.Model.Matricula;

[Serializable]
public class PaqueteProgramaModel : BaseModel
{
    [BasicAttr]
    [JsonPropertyName("CoPaquetePrograma")]
    public int? CoPaquetePrograma { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoPaquete")]
    public int? CoPaquete { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoPrograma")]
    public int? CoPrograma { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoCurso")]
    public int? CoCurso { get; set; }


    [JsonPropertyName("NuAula")] public string NuAula { get; set; }

    [BasicAttr]
    [JsonPropertyName("QtHora")]
    public int? QtHora { get; set; }

    [JsonPropertyName("QtMaxAlumno")] public int? QtMaxAlumno { get; set; }
    [JsonPropertyName("QtPension")] public int? QtPension { get; set; }

    [JsonPropertyName("TxDescripcionPrograma")]
    public string TxDescripcionPrograma { get; set; }

    [JsonPropertyName("NoCurso")] public string NoCurso { get; set; }

    [JsonPropertyName("TxDescripcionCurso")]
    public string TxDescripcionCurso { get; set; }

    [JsonPropertyName("NoProfesor")] public string NoProfesor { get; set; }


    [JsonPropertyName("NoSede")] public string NoSede { get; set; }

    //  [JsonPropertyName("ProgramaList")] public List<ProgramaModel> ProgramaList { get; set; }
}