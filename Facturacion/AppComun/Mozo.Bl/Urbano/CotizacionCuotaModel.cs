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
public partial class CotizacionCuotaModel : BaseModel
{
    [BasicAttr]
    [JsonPropertyName("CoProyecto")]
    public int? CoProyecto { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoCotizacion")]
    public int? CoCotizacion { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoCotizacionCuota")]
    public int? CoCotizacionCuota { get; set; }

    [BasicAttr]
    [JsonPropertyName("NuPeriodo")]
    public int? NuPeriodo { get; set; }

    [JsonPropertyName("SsSaldoCapital")] public decimal? SsSaldoCapital { get; set; }
    [JsonPropertyName("SsAmortizacion")] public decimal? SsAmortizacion { get; set; }
    [JsonPropertyName("SsInteres")] public decimal? SsInteres { get; set; }
    [JsonPropertyName("SsCuota")] public decimal? SsCuota { get; set; }
    [JsonPropertyName("SsComision")] public decimal? SsComision { get; set; }
    [JsonPropertyName("SsCuotaTotal")] public decimal? SsCuotaTotal { get; set; }
    [JsonPropertyName("SsAbono")] public decimal? SsAbono { get; set; }

    [JsonPropertyName("FeVencimiento")] public string FeVencimiento { get; set; }
    [JsonPropertyName("FePago")] public string FePago { get; set; }
    [JsonPropertyName("FlPago")] public int? FlPago { get; set; }
    [JsonPropertyName("CoModoPago")] public int? CoModoPago { get; set; }
    [JsonPropertyName("CoBanco")] public int? CoBanco { get; set; }
    [JsonPropertyName("NuDocumento")] public string NuDocumento { get; set; }
    [JsonPropertyName("NuOperacion")] public string NuOperacion { get; set; }
    [JsonPropertyName("TxDescripcion")] public string TxDescripcion { get; set; }
}

/*Reporte*/
public partial class CotizacionCuotaModel : BaseModel
{
    [JsonPropertyName("NoArchivoEmpresa")] public string NoArchivoEmpresa { get; set; }

    [JsonPropertyName("NoExtensionEmpresa")]
    public string NoExtensionEmpresa { get; set; }

    [JsonPropertyName("NoDireccion")] public string NoDireccion { get; set; }

    [JsonPropertyName("NoTelefonoEmpresa")]
    public string NoTelefonoEmpresa { get; set; }

    [JsonPropertyName("NoCorreoEmpresa")] public string NoCorreoEmpresa { get; set; }

    [JsonPropertyName("NuDocumentoCliente")]
    public string NuDocumentoCliente { get; set; }

    [JsonPropertyName("NoTipoDocumentoCliente")]
    public string NoTipoDocumentoCliente { get; set; }

    [JsonPropertyName("NoTipoDocumentoSiglaCliente")]
    public string NoTipoDocumentoSiglaCliente { get; set; }

    [JsonPropertyName("SsTotalFinanciado")]
    public decimal? SsTotalFinanciado { get; set; }

    [JsonPropertyName("QtCuotaPago")] public int? QtCuotaPago { get; set; }
    [JsonPropertyName("SsTotalPago")] public decimal? SsTotalPago { get; set; }

    [JsonPropertyName("NoCliente")] public string NoCliente { get; set; }

    [JsonPropertyName("QtPeriodo")] public int? QtPeriodo { get; set; }

    [JsonPropertyName("CoEtapa")] public int? CoEtapa { get; set; }
    [JsonPropertyName("FePagoFin")] public string FePagoFin { get; set; }
    [JsonPropertyName("FePagoIni")] public string FePagoIni { get; set; }

    [JsonPropertyName("NuLote")] public int? NuLote { get; set; }
    [JsonPropertyName("NoManzana")] public string NoManzana { get; set; }
    [JsonPropertyName("FlVencio")] public int? FlVencio { get; set; }

    [JsonPropertyName("FlTerminarDeuda")] public int? FlTerminarDeuda { get; set; }

    [JsonPropertyName("CoCuotaEditableSiguiente")]
    public int? CoCuotaEditableSiguiente { get; set; }

    [JsonPropertyName("CoCuotaEditableActual")]
    public int? CoCuotaEditableActual { get; set; }

    [JsonPropertyName("NoBanco")] public string NoBanco { get; set; }
    [JsonPropertyName("NoModoPago")] public string NoModoPago { get; set; }

    [JsonPropertyName("QtDiaVencimiento")] public int? QtDiaVencimiento { get; set; }
}