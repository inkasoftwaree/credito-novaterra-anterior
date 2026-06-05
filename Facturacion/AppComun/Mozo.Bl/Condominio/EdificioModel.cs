using System.Text.Json.Serialization;

using static Mozo.Comun.Helper.Global.Glo;

///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	10-04-2020	Created
///</history>
namespace Mozo.Model.Condominio;

[Serializable]
public class EdificioModel : BaseModel
{
    [BasicAttr]
    [JsonPropertyName("CoEdificio")]
    public int? CoEdificio { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoCondominio")]
    public int? CoCondominio { get; set; }

    [JsonPropertyName("NoCondominio")] public string NoCondominio { get; set; }
    [JsonPropertyName("NoEdificio")] public string NoEdificio { get; set; }
    [JsonPropertyName("NuEdificio")] public string NuEdificio { get; set; }

    [JsonPropertyName("PeriodoCol")] public IEnumerable<PeriodoModel> PeriodoCol { get; set; }
    [JsonPropertyName("ServicioCol")] public IEnumerable<ServicioModel> ServicioCol { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoTipoPredio")]
    public int? CoTipoPredio { get; set; }

    [JsonPropertyName("CoTabEdificio")] public int? CoTabEdificio { get; set; }
}