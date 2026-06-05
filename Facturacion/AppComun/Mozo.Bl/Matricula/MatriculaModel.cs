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
public class MatriculaModel : BaseModel
{
    [BasicAttr]
    [JsonPropertyName("CoMatricula")]
    public int? CoMatricula { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoAlumno")]
    public int? CoAlumno { get; set; }

    [JsonPropertyName("NoAlumno")] public string NoAlumno { get; set; }


    [JsonPropertyName("FeMatricula")] public string FeMatricula { get; set; }

    [BasicAttr]
    [JsonPropertyName("FlCertificado")]
    public int? FlCertificado { get; set; }


    [JsonPropertyName("NuDocumento")] public string NuDocumento { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoPaquete")]
    public int? CoPaquete { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoPrograma")]
    public int? CoPrograma { get; set; }


    [JsonPropertyName("NoPaquete")] public string NoPaquete { get; set; }
    [JsonPropertyName("FeInicio")] public string FeInicio { get; set; }
    [JsonPropertyName("FeFin")] public string FeFin { get; set; }
    [JsonPropertyName("SsMatricula")] public decimal? SsMatricula { get; set; }

    [JsonPropertyName("TxDescripcionCiclo")]
    public string TxDescripcionCiclo { get; set; }


    [JsonPropertyName("NoGrado")] public string NoGrado { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoGrado")]
    public int? CoGrado { get; set; }

    [JsonPropertyName("ProgramaList")] public List<ProgramaModel> ProgramaList { get; set; }
}