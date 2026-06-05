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
public class ConsumoModel : BaseModel
{
    [BasicAttr]
    [JsonPropertyName("CoConsumo")]
    public int? CoConsumo { get; set; }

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

    [BasicAttr]
    [JsonPropertyName("CoTipoServicio")]
    public int? CoTipoServicio { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoDeuda")]
    public int? CoDeuda { get; set; }
    //[JsonPropertyName("FlAcordadoInquilino")] public int? FlAcordadoInquilino { get; set; }

    [JsonPropertyName("NoTipoServicio")] public string NoTipoServicio { get; set; }

    [JsonPropertyName("NoEdificio")] public string NoEdificio { get; set; }


    [BasicAttr]
    [JsonPropertyName("CoPeriodo")]
    public int? CoPeriodo { get; set; }

    [JsonPropertyName("FlAcordadoInquilino")]
    public int? FlAcordadoInquilino { get; set; }

    [JsonPropertyName("FeLecturaAnterior")]
    public string FeLecturaAnterior { get; set; }

    [JsonPropertyName("NuLecturaAnterior")]
    public decimal? NuLecturaAnterior { get; set; }

    [JsonPropertyName("FeVencimiento")] public string FeVencimiento { get; set; }
    [JsonPropertyName("NuLecturaConsumo")] public decimal? NuLecturaConsumo { get; set; }

    [JsonPropertyName("SsMontoConsumo")] public decimal? SsMontoConsumo { get; set; }

    [JsonPropertyName("SsMontoConsumoPago")]
    public decimal? SsMontoConsumoPago { get; set; }

    //Begin: Campos de la deuda
    [JsonPropertyName("SsMontoConsumoAcordado")]
    public decimal? SsMontoConsumoAcordado { get; set; }

    [JsonPropertyName("SsMontoConsumoSinAcordar")]
    public decimal? SsMontoConsumoSinAcordar { get; set; }

    [JsonPropertyName("SsMontoConsumoPagoAcordado")]
    public decimal? SsMontoConsumoPagoAcordado { get; set; }

    [JsonPropertyName("SsMontoConsumoPagoSinAcordar")]
    public decimal? SsMontoConsumoPagoSinAcordar { get; set; }
    //End: Campos de la deuda


    [JsonPropertyName("NuLecturaActual")] public decimal? NuLecturaActual { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoCuenta")]
    public int? CoCuenta { get; set; }


    [JsonPropertyName("NuPiso")] public int? NuPiso { get; set; }
    [JsonPropertyName("NuPredio")] public string NuPredio { get; set; }
    [JsonPropertyName("NuMedidorAgua")] public string NuMedidorAgua { get; set; }

    [JsonPropertyName("NuMedidorElectrico")]
    public string NuMedidorElectrico { get; set; }

    [JsonPropertyName("NuArea")] public decimal? NuArea { get; set; }


    [JsonPropertyName("CoDeudaDetalle")] public int? CoDeudaDetalle { get; set; }


    [JsonPropertyName("NuLecturaInicial")] public decimal? NuLecturaInicial { get; set; }

    [JsonPropertyName("CoTipoServicioPadre")]
    public int? CoTipoServicioPadre { get; set; }


    [JsonPropertyName("CoEdificioConsumo")]
    public int? CoEdificioConsumo { get; set; }

    [JsonPropertyName("EdificioVista")] public EdificioVistaModel EdificioVista { get; set; }
    [JsonPropertyName("PredioVista")] public PredioVistaModel PredioVista { get; set; }
    [JsonPropertyName("EdificioProceso")] public EdificioProcesoModel EdificioProceso { get; set; }
    [JsonPropertyName("PredioProceso")] public PredioProcesoModel PredioProceso { get; set; }


    [JsonPropertyName("FeInicial")] public string FeInicial { get; set; }
    [JsonPropertyName("FeFinal")] public string FeFinal { get; set; }

    [JsonPropertyName("FeContrato")] public string FeContrato { get; set; }
    [JsonPropertyName("FeIniContrato")] public string FeIniContrato { get; set; }
    [JsonPropertyName("FeFinContrato")] public string FeFinContrato { get; set; }

    // Sistema de gastos
    [JsonPropertyName("CoMovimiento")] public int? CoMovimiento { get; set; }

    [JsonPropertyName("CoTipoPredio")] public int? CoTipoPredio { get; set; }
    [JsonPropertyName("CoPredioAlquiler")] public int? CoPredioAlquiler { get; set; }


    [JsonPropertyName("NoTipoPredio")] public string NoTipoPredio { get; set; }
    [JsonPropertyName("FeDocumento")] public string FeDocumento { get; set; }
    [JsonPropertyName("NuDocumento")] public string NuDocumento { get; set; }
    [JsonPropertyName("CoCalculo")] public int? CoCalculo { get; set; }
    [JsonPropertyName("FlAlquilado")] public int? FlAlquilado { get; set; }

    [JsonPropertyName("FlComprobantePago")]
    public int? FlComprobantePago { get; set; }

    [JsonPropertyName("NuOrden")] public int? NuOrden { get; set; }


    [JsonPropertyName("NuDocumentoInquilino")]
    public string NuDocumentoInquilino { get; set; }

    [JsonPropertyName("NoCompletoInquilino")]
    public string NoCompletoInquilino { get; set; }

    [JsonPropertyName("NoTipoDocumentoSiglaInquilino")]
    public string NoTipoDocumentoSiglaInquilino { get; set; }

    [JsonPropertyName("TxDescripcion")] public string TxDescripcion { get; set; }
}