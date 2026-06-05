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
public partial class PaqueteModel : BaseModel
{
    [BasicAttr]
    [JsonPropertyName("CoPaquete")]
    public int? CoPaquete { get; set; }

    [JsonPropertyName("NoPaquete")] public string NoPaquete { get; set; }
    [JsonPropertyName("FeInicio")] public string FeInicio { get; set; }
    [JsonPropertyName("FeFin")] public string FeFin { get; set; }
    [JsonPropertyName("SsMatricula")] public decimal? SsMatricula { get; set; }

    [JsonPropertyName("CoCategoria")] public int? CoCategoria { get; set; }
    [JsonPropertyName("NoCategoria")] public string NoCategoria { get; set; }
    [JsonPropertyName("TxDescripcion")] public string TxDescripcion { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoGrado")]
    public int? CoGrado { get; set; }

    [JsonPropertyName("NoGrado")] public string NoGrado { get; set; }

    [JsonPropertyName("ProgramaList")] public List<ProgramaModel> ProgramaList { get; set; }

    [JsonPropertyName("PaqueteProgramaList")]
    public List<PaqueteProgramaModel> PaqueteProgramaList { get; set; }

    [JsonPropertyName("FlPublicoGeneral")] public int? FlPublicoGeneral { get; set; }
}

public partial class PaqueteModel
{
    [JsonPropertyName("SsMonto")] public decimal? SsMonto { get; set; }
}