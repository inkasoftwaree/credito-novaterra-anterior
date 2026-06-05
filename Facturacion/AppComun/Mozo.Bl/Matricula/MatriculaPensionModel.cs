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
public class MatriculaPensionModel : BaseModel
{
    [BasicAttr]
    [JsonPropertyName("CoMatriculaPension")]
    public int? CoMatriculaPension { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoProgramaPension")]
    public int? CoProgramaPension { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoMatricula")]
    public int? CoMatricula { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoPrograma")]
    public int? CoPrograma { get; set; }


    [JsonPropertyName("SsMonto")] public decimal? SsMonto { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoBanco")]
    public int? CoBanco { get; set; }

    [JsonPropertyName("NuDocumento")] public string NuDocumento { get; set; }

    [JsonPropertyName("NoBanco")] public string NoBanco { get; set; }

    [JsonPropertyName("FlPago")] public int? FlPago { get; set; }

    [JsonPropertyName("NuOrden")] public int? NuOrden { get; set; }

    [JsonPropertyName("FeVencimiento")] public string FeVencimiento { get; set; }


    [JsonPropertyName("CoTipoPension")] public int? CoTipoPension { get; set; }
    [JsonPropertyName("NoTipoPension")] public string NoTipoPension { get; set; }

    [JsonPropertyName("NoTipoPensionSigla")]
    public string NoTipoPensionSigla { get; set; }

    [JsonPropertyName("NuOrdenTipoPension")]
    public int? NuOrdenTipoPension { get; set; }

    [JsonPropertyName("CoPaquete")] public int? CoPaquete { get; set; }
    [JsonPropertyName("NoPaquete")] public string NoPaquete { get; set; }
    [JsonPropertyName("FeInicio")] public string FeInicio { get; set; }
    [JsonPropertyName("FeFin")] public string FeFin { get; set; }
    [JsonPropertyName("SsMatricula")] public decimal? SsMatricula { get; set; }
    [JsonPropertyName("CoGrado")] public int? CoGrado { get; set; }

    [JsonPropertyName("NoCurso")] public string NoCurso { get; set; }

    [JsonPropertyName("TxDescripcionCurso")]
    public string TxDescripcionCurso { get; set; }

    [JsonPropertyName("NoAlumno")] public string NoAlumno { get; set; }
}