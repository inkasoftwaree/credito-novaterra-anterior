using System.Text.Json.Serialization;

using static Mozo.Comun.Helper.Global.Glo;

///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	16/11/2021	Created
///</history>
namespace Mozo.Model.Urbano;

[Serializable]
public partial class CotizacionModel : BaseModel
{
    [BasicAttr]
    [JsonPropertyName("CoProyecto")]
    public int? CoProyecto { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoCotizacion")]
    public int? CoCotizacion { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoCliente")]
    public int? CoCliente { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoEtapa")]
    public int? CoEtapa { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoLote")]
    public int? CoLote { get; set; }

    [JsonPropertyName("NoCliente")] public string NoCliente { get; set; }

    [JsonPropertyName("NoProyecto")] public string NoProyecto { get; set; }

    [JsonPropertyName("SsCostoTotal")] public decimal? SsCostoTotal { get; set; }
    [JsonPropertyName("QtPeriodo")] public int? QtPeriodo { get; set; }

    [JsonPropertyName("SsInicial")] public decimal? SsInicial { get; set; }
    [JsonPropertyName("SsFinanciado")] public decimal? SsFinanciado { get; set; }
    [JsonPropertyName("PqInteresAnual")] public decimal? PqInteresAnual { get; set; }
    [JsonPropertyName("PqInteresMensual")] public decimal? PqInteresMensual { get; set; }
    [JsonPropertyName("NoEtapa")] public string NoEtapa { get; set; }
    [JsonPropertyName("SsInteres")] public decimal? SsInteres { get; set; }
    [JsonPropertyName("CoBono")] public int? CoBono { get; set; }

    [JsonPropertyName("SsTotalFinanciado")]
    public decimal? SsTotalFinanciado { get; set; }

    [JsonPropertyName("SsCuota")] public decimal? SsCuota { get; set; }

    [JsonPropertyName("NuDocumentoCliente")]
    public string NuDocumentoCliente { get; set; }

    [JsonPropertyName("NoTipoDocumentoCliente")]
    public string NoTipoDocumentoCliente { get; set; }

    [JsonPropertyName("NoTipoDocumentoSiglaCliente")]
    public string NoTipoDocumentoSiglaCliente { get; set; }


    [JsonPropertyName("NoManzana")] public string NoManzana { get; set; }
    [JsonPropertyName("NuLote")] public int? NuLote { get; set; }
    [JsonPropertyName("NuArea")] public decimal? NuArea { get; set; }
    [JsonPropertyName("NuAreaLibre")] public decimal? NuAreaLibre { get; set; }
    [JsonPropertyName("NuAreaTechada")] public decimal? NuAreaTechada { get; set; }


    [JsonPropertyName("FeCotizacion")] public string FeCotizacion { get; set; }
    [JsonPropertyName("FePrimeraCuota")] public string FePrimeraCuota { get; set; }
    [JsonPropertyName("QtCuotaVencida")] public int? QtCuotaVencida { get; set; }

    [JsonPropertyName("QtCuotaPago")] public int? QtCuotaPago { get; set; }

    [JsonPropertyName("SsTotalPago")] public decimal? SsTotalPago { get; set; }

    [JsonPropertyName("CoVendedor")] public int? CoVendedor { get; set; }
    [JsonPropertyName("NoVendedor")] public string NoVendedor { get; set; }

    [JsonPropertyName("CoModoPago")] public int? CoModoPago { get; set; }

    [JsonPropertyName("CoDocumentoTributario")]
    public int? CoDocumentoTributario { get; set; }

    [JsonPropertyName("NuDocumento")] public string NuDocumento { get; set; }
}

/*Reporte*/
public partial class CotizacionModel : BaseModel
{
    [JsonPropertyName("NoDireccion")] public string NoDireccion { get; set; }
    [JsonPropertyName("NoTelefono")] public string NoTelefono { get; set; }
    [JsonPropertyName("NoCorreo")] public string NoCorreo { get; set; }
    [JsonPropertyName("NoArchivoEmpresa")] public string NoArchivoEmpresa { get; set; }

    [JsonPropertyName("NoExtensionEmpresa")]
    public string NoExtensionEmpresa { get; set; }

    [JsonPropertyName("NoArchivoProyecto")]
    public string NoArchivoProyecto { get; set; }

    [JsonPropertyName("NoExtensionProyecto")]
    public string NoExtensionProyecto { get; set; }

    [JsonPropertyName("NoTipoDocumentoTributario")]
    public string NoTipoDocumentoTributario { get; set; }

    [JsonPropertyName("NoModoPago")] public string NoModoPago { get; set; }


    [JsonPropertyName("FeCotizacionIni")] public string FeCotizacionIni { get; set; }
    [JsonPropertyName("FeCotizacionFin")] public string FeCotizacionFin { get; set; }
}