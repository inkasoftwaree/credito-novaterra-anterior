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
public class PredioModel : BaseModel
{
    [JsonPropertyName("CoVistaPredio")] public int? CoVistaPredio { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoPredio")]
    public int? CoPredio { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoCondominio")]
    public int? CoCondominio { get; set; }

    [JsonPropertyName("CoDeuda")] public int? CoDeuda { get; set; }

    [JsonPropertyName("CoDeudaDetalle")] public int? CoDeudaDetalle { get; set; }


    [JsonPropertyName("SsMontoConsumoDeuda")]
    public decimal? SsMontoConsumoDeuda { get; set; }

    [JsonPropertyName("SsMontoConsumoPagoDeuda")]
    public decimal? SsMontoConsumoPagoDeuda { get; set; }


    [JsonPropertyName("NoCondominio")] public string NoCondominio { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoEdificio")]
    public int? CoEdificio { get; set; }

    [JsonPropertyName("CoDueno")] public int? CoDueno { get; set; }

    [JsonPropertyName("NuPiso")] public int? NuPiso { get; set; }
    [JsonPropertyName("NuPredio")] public string NuPredio { get; set; }
    [JsonPropertyName("NuArea")] public decimal? NuArea { get; set; }
    [JsonPropertyName("NuPartida")] public string NuPartida { get; set; }

    [JsonPropertyName("NuMedidorElectrico")]
    public string NuMedidorElectrico { get; set; }

    [JsonPropertyName("NuMedidorAgua")] public string NuMedidorAgua { get; set; }


    [JsonPropertyName("Archivo")] public ArchivoModel Archivo { get; set; }

    [JsonPropertyName("ArchivoPredioAlquiler")]
    public ArchivoModel ArchivoPredioAlquiler { get; set; }


    [JsonPropertyName("NoEdificio")] public string NoEdificio { get; set; }


    [JsonPropertyName("CoPeriodo")] public int? CoPeriodo { get; set; }

    //[JsonPropertyName("ConsumoInicialCol")] public List<BeConsumoInicial> ConsumoInicialCol { get; set; }

    [JsonPropertyName("ConsumoCol")] public List<ConsumoModel> ConsumoCol { get; set; }

    [JsonPropertyName("Deuda")] public DeudaModel Deuda { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoCuenta")]
    public int? CoCuenta { get; set; }

    [JsonPropertyName("ServicioCol")] public List<ServicioModel> ServicioCol { get; set; }

    [JsonPropertyName("ServicioPredioList")]
    public List<ServicioPredioModel> ServicioPredioList { get; set; }

    [JsonPropertyName("PredioAlquilerCol")]
    public List<PredioAlquilerModel> PredioAlquilerCol { get; set; }

    [JsonPropertyName("CoTipoServicio")] public int? CoTipoServicio { get; set; }


    [JsonPropertyName("CoPredioAlquiler")] public int? CoPredioAlquiler { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoTipoPredio")]
    public int? CoTipoPredio { get; set; }

    [JsonPropertyName("NuDocumentoInquilino")]
    public string NuDocumentoInquilino { get; set; }

    [JsonPropertyName("NoCompletoInquilino")]
    public string NoCompletoInquilino { get; set; }

    [JsonPropertyName("NoTipoDocumentoSiglaInquilino")]
    public string NoTipoDocumentoSiglaInquilino { get; set; }

    [JsonPropertyName("NuDocumentoDueno")] public string NuDocumentoDueno { get; set; }
    [JsonPropertyName("NoCompletoDueno")] public string NoCompletoDueno { get; set; }

    [JsonPropertyName("NoTipoDocumentoSiglaDueno")]
    public string NoTipoDocumentoSiglaDueno { get; set; }

    [JsonPropertyName("FlAlquilado")] public int? FlAlquilado { get; set; }
    [JsonPropertyName("TxDescripcion")] public string TxDescripcion { get; set; }

    [JsonPropertyName("NoTipoPredio")] public string NoTipoPredio { get; set; }

    [JsonPropertyName("CoTabPredio")] public int? CoTabPredio { get; set; }

    [JsonPropertyName("NoExtensionPredioAlquiler")]
    public string NoExtensionPredioAlquiler { get; set; }

    //        TblPredio.NoArchivo,
    //TblPredio.NoExtension,
    //TblPredioAlquiler.NoArchivo As NoArchivoAlquiler,
    //TblPredioAlquiler.NoExtension As NoExtensionAlquiler,
}