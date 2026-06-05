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
public class MatriculaNotaModel : BaseModel
{
    [BasicAttr]
    [JsonPropertyName("CoMatriculaNota")]
    public int? CoMatriculaNota { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoProgramaNota")]
    public int? CoProgramaNota { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoMatricula")]
    public int? CoMatricula { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoAlumno")]
    public int? CoAlumno { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoCurso")]
    public int? CoCurso { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoPrograma")]
    public int? CoPrograma { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoTipoNota")]
    public int? CoTipoNota { get; set; }

    [JsonPropertyName("NuNota")] public decimal? NuNota { get; set; }
    [JsonPropertyName("TxDescripcion")] public string TxDescripcion { get; set; }

    [BasicAttr]
    [JsonPropertyName("PqPeso")]
    public decimal? PqPeso { get; set; }

    [JsonPropertyName("NoTipoNota")] public string NoTipoNota { get; set; }

    [JsonPropertyName("NoTipoNotaSigla")] public string NoTipoNotaSigla { get; set; }

    [JsonPropertyName("NoAlumno")] public string NoAlumno { get; set; }
    [JsonPropertyName("NuDocumento")] public string NuDocumento { get; set; }

    [JsonPropertyName("CoPaquete")] public int? CoPaquete { get; set; }

    [JsonPropertyName("NoPaquete")] public string NoPaquete { get; set; }

    [JsonPropertyName("NoPrograma")] public string NoPrograma { get; set; }

    [JsonPropertyName("QtHorario")] public int? QtHorario { get; set; }
    [JsonPropertyName("QtFalta")] public int? QtFalta { get; set; }
    [JsonPropertyName("NuOrdenTipoNota")] public int? NuOrdenTipoNota { get; set; }

    [JsonPropertyName("NoCurso")] public string NoCurso { get; set; }
    [JsonPropertyName("NoGrado")] public string NoGrado { get; set; }

    public decimal? PqFaltda()
    {
        if (QtFalta > 0)
            return (decimal)QtFalta / (decimal)QtHorario * 100;
        return 0;
    }
}