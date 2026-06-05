using System.Text.Json.Serialization;

using Mozo.Model.Contabilidad;
using Mozo.Model.Maestro;

using static Mozo.Comun.Helper.Global.Glo;

///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	21/09/2021	Created
///</history>
namespace Mozo.Model.Facturacion;

[Serializable]
public partial class CompraModel : BaseModel
{
    [BasicAttr][JsonPropertyName("CoCompra")] public int? CoCompra { get; set; }

    [BasicAttr][JsonPropertyName("CoTipoDocumento")] public int? CoTipoDocumento { get; set; }

    [JsonPropertyName("NuSerie")] public string? NuSerie { get; set; }
    [JsonPropertyName("NuDocumento")] public string? NuDocumento { get; set; }
    [JsonPropertyName("FeCompra")] public string? FeCompra { get; set; }
    [JsonPropertyName("FeVencimiento")] public string? FeVencimiento { get; set; }
    [JsonPropertyName("CoMoneda")] public int? CoMoneda { get; set; }
    [JsonPropertyName("CoLocal")] public int? CoLocal { get; set; }
    [JsonPropertyName("CoTipoCambio")] public int? CoTipoCambio { get; set; }

    [BasicAttr][JsonPropertyName("CoProveedor")] public int? CoProveedor { get; set; }

    [JsonPropertyName("SsPrecio")] public decimal? SsPrecio { get; set; }

    [JsonPropertyName("SsImpuesto")] public decimal? SsImpuesto { get; set; }



    [JsonPropertyName("FlImpuestoIncluyePrecio")] public int? FlImpuestoIncluyePrecio { get; set; }

    [JsonPropertyName("SsDescuento")] public decimal? SsDescuento { get; set; }
    [JsonPropertyName("NuNotaEntrada")] public int? NuNotaEntrada { get; set; }

    [JsonPropertyName("CoModoPago")] public int? CoModoPago { get; set; }
    [JsonPropertyName("CoMedioPago")] public int? CoMedioPago { get; set; }

    [JsonPropertyName("TxDescripcion")] public string? TxDescripcion { get; set; }

}
public partial class CompraModel
{
    [JsonPropertyName("SsTotal")]
    public decimal? SsTotal
    {
        get
        {


            return SsPrecio + SsImpuesto;
        }
    }
    [JsonPropertyName("NoDocumento")]
    public string? NoDocumento
    {
        get
        {

            return NoTipoDocumentoSigla + " " + NuDocumento;
        }
    }

    [JsonPropertyName("NoMoneda")] public string? NoMoneda { get; set; }
    [JsonPropertyName("NoMonedaSigla")] public string? NoMonedaSigla { get; set; }
    [JsonPropertyName("NoModoPago")] public string? NoModoPago { get; set; }
    [JsonPropertyName("NoMedioPago")] public string? NoMedioPago { get; set; }

    [JsonPropertyName("TipoCambio")] public TipoCambioModel? TipoCambio { get; set; }
    [JsonPropertyName("Proveedor")] public PersonaModel? Proveedor { get; set; }
    [JsonPropertyName("Filter")] public FilterModel? Filter { get; set; }



}