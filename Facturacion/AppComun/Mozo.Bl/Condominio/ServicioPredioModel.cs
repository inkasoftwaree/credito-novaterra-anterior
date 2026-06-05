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
public class ServicioPredioModel : BaseModel
{
    [BasicAttr]
    [JsonPropertyName("CoCondominio")]
    public int? CoCondominio { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoEdificio")]
    public int? CoEdificio { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoTipoServicio")]
    public int? CoTipoServicio { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoTipoServicioPadre")]
    public int? CoTipoServicioPadre { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoTipoPredio")]
    public int? CoTipoPredio { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoCuenta")]
    public int? CoCuenta { get; set; }

    [JsonPropertyName("NuOrden")] public int? NuOrden { get; set; }
    [JsonPropertyName("NoTipoServicio")] public string NoTipoServicio { get; set; }

    [JsonPropertyName("NoTipoServicioPadre")]
    public string NoTipoServicioPadre { get; set; }

    [JsonPropertyName("NoCalculo")] public string NoCalculo { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoCalculo")]
    public int? CoCalculo { get; set; }

    [JsonPropertyName("FlComprobantePago")]
    public int? FlComprobantePago { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoPeriodo")]
    public int? CoPeriodo { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoServicioPredio")]
    public int? CoServicioPredio { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoServicio")]
    public int? CoServicio { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoPredio")]
    public int? CoPredio { get; set; }

    [JsonPropertyName("NuLecturaInicial")] public decimal? NuLecturaInicial { get; set; }
    [JsonPropertyName("SsMontoConsumo")] public decimal? SsMontoConsumo { get; set; }

    [JsonPropertyName("FlAcordadoInquilino")]
    public int? FlAcordadoInquilino { get; set; }


    [JsonPropertyName("EdificioVista")] public EdificioVistaModel EdificioVista { get; set; }
    [JsonPropertyName("PredioVista")] public PredioVistaModel PredioVista { get; set; }
    [JsonPropertyName("EdificioProceso")] public EdificioProcesoModel EdificioProceso { get; set; }
    [JsonPropertyName("PredioProceso")] public PredioProcesoModel PredioProceso { get; set; }

    //[JsonPropertyName("NuPiso")] public int? NuPiso { get; set; }
    //[JsonPropertyName("NuPredio")] public string NuPredio { get; set; }
    //[JsonPropertyName("NoCondominio")] public string NoCondominio { get; set; }
    //[JsonPropertyName("NoEdificio")] public string NoEdificio { get; set; }
}