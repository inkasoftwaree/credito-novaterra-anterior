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
public class DeudaModel : BaseModel
{
    [BasicAttr]
    [JsonPropertyName("NuAnno")]
    public int? NuAnno { get; set; }

    [JsonPropertyName("CoTipoServicio")] public int? CoTipoServicio { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoDeuda")]
    public int? CoDeuda { get; set; }


    [BasicAttr]
    [JsonPropertyName("CoPeriodo")]
    public int? CoPeriodo { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoCondominio")]
    public int? CoCondominio { get; set; }

    [JsonPropertyName("NoCondominio")] public string NoCondominio { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoEdificio")]
    public int? CoEdificio { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoPredio")]
    public int? CoPredio { get; set; }


    [JsonPropertyName("SsMontoConsumoAcordado")]
    public decimal? SsMontoConsumoAcordado { get; set; }

    [JsonPropertyName("SsMontoConsumoSinAcordar")]
    public decimal? SsMontoConsumoSinAcordar { get; set; }

    [JsonPropertyName("SsMontoConsumoPagoAcordado")]
    public decimal? SsMontoConsumoPagoAcordado { get; set; }

    [JsonPropertyName("SsMontoConsumoPagoSinAcordar")]
    public decimal? SsMontoConsumoPagoSinAcordar { get; set; }


    [JsonPropertyName("DetalleDeudaCol")] public List<DeudaDetalleModel> DetalleDeudaList { get; set; }


    [JsonPropertyName("NuArea")] public decimal? NuArea { get; set; }

    [JsonPropertyName("NuPiso")] public int? NuPiso { get; set; }
    [JsonPropertyName("NuPredio")] public string NuPredio { get; set; }
    [JsonPropertyName("NuMedidorAgua")] public string NuMedidorAgua { get; set; }

    [JsonPropertyName("NuMedidorElectrico")]
    public string NuMedidorElectrico { get; set; }

    //[JsonPropertyName("SsMontoAlquiler")] public decimal? SsMontoAlquiler { get; set; }


    [JsonPropertyName("NoEdificio")] public string NoEdificio { get; set; }

    [JsonPropertyName("FeInicial")] public string FeInicial { get; set; }
    [JsonPropertyName("FeFinal")] public string FeFinal { get; set; }

    [JsonPropertyName("FeContrato")] public string FeContrato { get; set; }
    [JsonPropertyName("FeIniContrato")] public string FeIniContrato { get; set; }
    [JsonPropertyName("FeFinContrato")] public string FeFinContrato { get; set; }
    [JsonPropertyName("NoPeriodo")] public string NoPeriodo { get; set; }


    [JsonPropertyName("NoCompletoInquilino")]
    public string NoCompletoInquilino { get; set; }

    [JsonPropertyName("NoTipoDocumentoSiglaInquilino")]
    public string NoTipoDocumentoSiglaInquilino { get; set; }

    [JsonPropertyName("NuDocumentoInquilino")]
    public string NuDocumentoInquilino { get; set; }


    [JsonPropertyName("CoTipoPredio")] public int? CoTipoPredio { get; set; }
    [JsonPropertyName("CoPredioAlquiler")] public int? CoPredioAlquiler { get; set; }

    [JsonPropertyName("FlAlquilado")] public int? FlAlquilado { get; set; }
    [JsonPropertyName("CoInquilino")] public int? CoInquilino { get; set; }
}