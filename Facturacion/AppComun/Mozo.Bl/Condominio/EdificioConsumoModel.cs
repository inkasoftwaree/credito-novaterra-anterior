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
public class EdificioConsumoModel : BaseModel
{
    [BasicAttr]
    [JsonPropertyName("CoEdificioConsumo")]
    public int? CoEdificioConsumo { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoCuenta")]
    public int? CoCuenta { get; set; }

    [BasicAttr]
    [JsonPropertyName("NuPiso")]
    public int? NuPiso { get; set; }

    [JsonPropertyName("NuPredio")] public string NuPredio { get; set; }
    [JsonPropertyName("NuMedidorAgua")] public string NuMedidorAgua { get; set; }
    [JsonPropertyName("NuEdificio")] public string NuEdificio { get; set; }

    [JsonPropertyName("NuMedidorElectrico")]
    public string NuMedidorElectrico { get; set; }

    [JsonPropertyName("CoPeriodo")] public int? CoPeriodo { get; set; }
    [JsonPropertyName("CoCondominio")] public int? CoCondominio { get; set; }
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

    [JsonPropertyName("FeVencimiento")] public string FeVencimiento { get; set; }
    [JsonPropertyName("NuLecturaActual")] public decimal? NuLecturaActual { get; set; }

    [JsonPropertyName("NuLecturaAnterior")]
    public decimal? NuLecturaAnterior { get; set; }

    [JsonPropertyName("NuLecturaConsumo")] public decimal? NuLecturaConsumo { get; set; }

    //[JsonPropertyName("ServicioCalculoCol")] public List<BeServicioCalculo> ServicioCalculoCol { get; set; }

    //[JsonPropertyName("ServicioCalculo")] public BeServicioCalculo ServicioCalculo { get; set; }


    [JsonPropertyName("SsMontoConsumo")] public decimal? SsMontoConsumo { get; set; }


    [JsonPropertyName("NoEdificio")] public string NoEdificio { get; set; }

    [JsonPropertyName("NoTipoServicio")] public string NoTipoServicio { get; set; }


    [JsonPropertyName("NuLecturaInicial")] public decimal? NuLecturaInicial { get; set; }


    [JsonPropertyName("CoTipoServicioPadre")]
    public int? CoTipoServicioPadre { get; set; }

    [JsonPropertyName("CoServicio")] public int? CoServicio { get; set; }

    [JsonPropertyName("EdificioVista")] public EdificioVistaModel EdificioVista { get; set; }
    [JsonPropertyName("PredioVista")] public PredioVistaModel PredioVista { get; set; }
    [JsonPropertyName("EdificioProceso")] public EdificioProcesoModel EdificioProceso { get; set; }

    [JsonPropertyName("PredioProceso")] public PredioProcesoModel PredioProceso { get; set; }
    //[JsonPropertyName("NoTipoPredioIncluye")] public string NoTipoPredioIncluye { get; set; }

    [JsonPropertyName("NoCalculo")] public string NoCalculo { get; set; }


    [JsonPropertyName("FlComprobantePago")]
    public int? FlComprobantePago { get; set; }


    [JsonPropertyName("NuDocumento")] public string NuDocumento { get; set; }
    [JsonPropertyName("FeDocumento")] public string FeDocumento { get; set; }
    [JsonPropertyName("CoCalculo")] public int? CoCalculo { get; set; }
    [JsonPropertyName("CoTipoPredio")] public int? CoTipoPredio { get; set; }

    [JsonPropertyName("TxDescripcion")] public string TxDescripcion { get; set; }
    [JsonPropertyName("NuAnno")] public int? NuAnno { get; set; }

    [JsonPropertyName("FlAcordadoInquilino")]
    public int? FlAcordadoInquilino { get; set; }

    [JsonPropertyName("NuOrden")] public int? NuOrden { get; set; }
}