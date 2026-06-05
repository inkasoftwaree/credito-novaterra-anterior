using System.Text.Json.Serialization;

using Mozo.Model.Inventario;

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
public partial class VentaDetalleModel : BaseModel
{
    [BasicAttr]
    [JsonPropertyName("CoVentaDetalle")]
    public int? CoVentaDetalle { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoVenta")]
    public int? CoVenta { get; set; }

    [JsonPropertyName("NuOrden")] public int? NuOrden { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoArticulo")]
    public int? CoArticulo { get; set; }

    [JsonPropertyName("QtArticulo")] public int? QtArticulo { get; set; }
    [JsonPropertyName("SsPrecio")] public decimal? SsPrecio { get; set; }
    [JsonPropertyName("CoImpuesto")] public int? CoImpuesto { get; set; }
    [JsonPropertyName("SsImpuesto")] public decimal? SsImpuesto { get; set; }
    [JsonPropertyName("PqDescuento")] public decimal? PqDescuento { get; set; }
    [JsonPropertyName("SsDescuento")] public decimal? SsDescuento { get; set; }
    [JsonPropertyName("SsPrecioIngresado")] public decimal? SsPrecioIngresado { get; set; }

    [JsonPropertyName("PqImpuesto")] public decimal? PqImpuesto { get; set; }
    [JsonPropertyName("SsPrecioTotal")] public decimal? SsPrecioTotal { get; set; }

    [JsonPropertyName("CoLocal")] public int? CoLocal { get; set; }
    [JsonPropertyName("CoAlmacen")] public int? CoAlmacen { get; set; }

}
public partial class VentaDetalleModel
{
    [JsonPropertyName("NoSerie")] public string NoSerie { get; set; }
    [JsonPropertyName("NoLocal")] public string NoLocal { get; set; }
    [JsonPropertyName("NoAlmacen")] public string NoAlmacen { get; set; }

    [JsonPropertyName("NoImpuesto")] public string NoImpuesto { get; set; }
    [JsonPropertyName("NoImpuestoSigla")] public string NoImpuestoSigla { get; set; }
    [JsonPropertyName("NoImpuestoValor")] public string NoImpuestoValor { get; set; }

    [JsonPropertyName("NoMonedaSigla")] public string NoMonedaSigla { get; set; }
    [JsonPropertyName("NoMoneda")] public string NoMoneda { get; set; }

    [JsonPropertyName("Articulo")] public ArticuloModel Articulo { get; set; }
}