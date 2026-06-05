using System.Text.Json.Serialization;

using static Mozo.Comun.Helper.Global.Glo;

///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	31/03/2022	Created
///</history>
namespace Mozo.Model.Empresa;

[Serializable]
public class EstadisticaModel : BaseModel
{
    [BasicAttr]
    [JsonPropertyName("CoEstadistica")]
    public int? CoEstadistica { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoGrupo")]
    public int? CoGrupo { get; set; }

    [JsonPropertyName("NoGrupo")] public string NoGrupo { get; set; }
    [JsonPropertyName("NoVariable")] public string NoVariable { get; set; }
    [JsonPropertyName("NuValor")] public int? NuValor { get; set; }
}