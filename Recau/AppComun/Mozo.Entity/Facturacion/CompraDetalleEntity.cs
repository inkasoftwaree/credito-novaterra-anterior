
using Mozo.Entity.Inventario;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	20/09/2021	Created
///</history>
namespace Mozo.Entity.Facturacion;

public partial class CompraDetalleEntity : BaseEntity
{
    public int? CoCompraDetalle { get; set; }
    public int? CoCompra { get; set; }
    public int? NuOrden { get; set; }
    public int? CoArticulo { get; set; }
    public int? QtArticulo { get; set; }
    public decimal? SsPrecio { get; set; }
    public int? CoImpuesto { get; set; }
    public decimal? SsImpuesto { get; set; }
    public decimal? SsDescuento { get; set; }
    public decimal? PqDescuento { get; set; }
    public decimal? PqImpuesto { get; set; }

    public decimal? SsPrecioTotal { get; set; }

    public int? CoLocal { get; set; }
    public int? CoAlmacen { get; set; }
}

public partial class CompraDetalleEntity
{

    public decimal? SsPrecioIngresado { get; set; }
    public string NoImpuesto { get; set; }
    public string NoImpuestoSigla { get; set; }
    public string NoImpuestoValor { get; set; }

    public string NoMonedaSigla { get; set; }
    public string NoMoneda { get; set; }
    public string NoSerie { get; set; }


    public ArticuloEntity Articulo { get; set; }

}