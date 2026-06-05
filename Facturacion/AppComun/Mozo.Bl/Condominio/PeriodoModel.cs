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
public class PeriodoModel : BaseModel
{
    [BasicAttr]
    [JsonPropertyName("CoPeriodo")]
    public int? CoPeriodo { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoCondominio")]
    public int? CoCondominio { get; set; }

    [JsonPropertyName("NoCondominio")] public string NoCondominio { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoPredio")]
    public int? CoPredio { get; set; }

    [JsonPropertyName("QtPredio")] public int? QtPredio { get; set; }


    [BasicAttr]
    [JsonPropertyName("CoEdificio")]
    public int? CoEdificio { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoTipoServicio")]
    public int? CoTipoServicio { get; set; }

    [JsonPropertyName("NuOrden")] public int? NuOrden { get; set; }
    [JsonPropertyName("NuAnno")] public int? NuAnno { get; set; }


    [JsonPropertyName("FeInicial")] public string FeInicial { get; set; }
    [JsonPropertyName("FeFinal")] public string FeFinal { get; set; }

    [JsonPropertyName("NoEdificio")] public string NoEdificio { get; set; }

    [JsonPropertyName("NoTipoPredio")] public string NoTipoPredio { get; set; }

    [JsonPropertyName("ConsumoCol")] public List<ConsumoModel> ConsumoCol { get; set; }

    [JsonPropertyName("PredioCol")] public List<PredioModel> PredioCol { get; set; }

    [JsonPropertyName("QtConsumo")] public int? QtConsumo { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoTipoPredio")]
    public int? CoTipoPredio { get; set; }

    [JsonPropertyName("NoPeriodo")] public string NoPeriodo { get; set; }

    [JsonPropertyName("TxDescripcion")] public string TxDescripcion { get; set; }
}