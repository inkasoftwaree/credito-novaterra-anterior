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
public class CursoModel : BaseModel
{
    [BasicAttr]
    [JsonPropertyName("CoCurso")]
    public int? CoCurso { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoCategoria")]
    public int? CoCategoria { get; set; }

    [JsonPropertyName("NoCategoria")] public string NoCategoria { get; set; }
    [JsonPropertyName("NoCurso")] public string NoCurso { get; set; }

    [BasicAttr]
    [JsonPropertyName("QtHora")]
    public int? QtHora { get; set; }

    [JsonPropertyName("TxDescripcion")] public string TxDescripcion { get; set; }
}