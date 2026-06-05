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
public partial class VentaModel : BaseModel
{
    [BasicAttr]
    [JsonPropertyName("CoVenta")]
    public int? CoVenta { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoLocal")]
    public int? CoLocal { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoTipoDocumento")]
    public int? CoTipoDocumento { get; set; }

    [JsonPropertyName("NuSerie")] public string NuSerie { get; set; }
    [JsonPropertyName("NuDocumento")] public int? NuDocumento { get; set; }
    [JsonPropertyName("FeVenta")] public string FeVenta { get; set; }
    [JsonPropertyName("FeVencimiento")] public string FeVencimiento { get; set; }
    [JsonPropertyName("CoMoneda")] public int? CoMoneda { get; set; }
    [JsonPropertyName("CoTipoCambio")] public int? CoTipoCambio { get; set; }
    [JsonPropertyName("CoCliente")] public int? CoCliente { get; set; }
    [JsonPropertyName("SsPrecio")] public decimal? SsPrecio { get; set; }
    [JsonPropertyName("SsImpuesto")] public decimal? SsImpuesto { get; set; }
    [JsonPropertyName("SsDescuento")] public decimal? SsDescuento { get; set; }
    [JsonPropertyName("NuNotaSalida")] public int? NuNotaSalida { get; set; }
    [JsonPropertyName("CoModoPago")] public int? CoModoPago { get; set; }
    [JsonPropertyName("CoMedioPago")] public int? CoMedioPago { get; set; }
    [JsonPropertyName("TxDescripcion")] public string TxDescripcion { get; set; }

}
public partial class VentaModel
{
    [JsonPropertyName("NoModoPago")] public string NoModoPago { get; set; }
    [JsonPropertyName("NoMedioPago")] public string NoMedioPago { get; set; }
    [JsonPropertyName("NoMoneda")] public string NoMoneda { get; set; }
    [JsonPropertyName("NoMonedaSigla")] public string NoMonedaSigla { get; set; }

    [JsonPropertyName("TipoCambio")] public TipoCambioModel TipoCambio { get; set; }
    [JsonPropertyName("Cliente")] public PersonaModel Cliente { get; set; }
    [JsonPropertyName("Filter")] public FilterModel Filter { get; set; }

}