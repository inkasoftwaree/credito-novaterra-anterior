
using Mozo.Entity.Maestro;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	20/09/2021	Created
///</history>

namespace Mozo.Entity.Inventario;

public partial class ArticuloEntity : BaseEntity
{
    public int? CoArticulo { get; set; }
    public int? CoArticuloNorma { get; set; }
    public int? CoFamilia { get; set; }
    public int? CoClase { get; set; }
    public int? CoMarca { get; set; }
    public int? CoLaboratorio { get; set; }
    public int? CoUnidadEntrada { get; set; }
    public int? CoUnidadSalida { get; set; }
    public int? QtUnidadEntrada { get; set; }
    public int? QtUnidadSalida { get; set; }


    public string NoArticulo { get; set; }
    public string NoModelo { get; set; }
    public string NoCodigo { get; set; }
    public int? CoMoneda { get; set; }


    public decimal? SsPrecioCompra { get; set; }


    public decimal? PqDescuento { get; set; }
    public int? CoImpuesto { get; set; }
    public int? CoProveedor { get; set; }

    public decimal? PqMargenMinimo { get; set; }
    public int? CoProveedorPrincipal { get; set; }

    public string CoCuentaContable { get; set; }
    public string CoCuentaCostoVenta { get; set; }
    public string CoCuentaInventario { get; set; }

    public int? FlPadre { get; set; }
    public string FeAlta { get; set; }
    public string TxDescripcion { get; set; }
}

public partial class ArticuloEntity
{
    public int? CoSegmentoGrupo { get; set; }
    public int? CoSegmento { get; set; }

    public string NoSegmentoGrupo { get; set; }
    public string NoEstadoAlmacen { get; set; }
    public string NoSegmento { get; set; }
    public string NoFamilia { get; set; }
    public string NoClase { get; set; }
    public string CoSunat { get; set; }
    public string NoMarca { get; set; }
    public string NoLaboratorio { get; set; }

    public string NoMoneda { get; set; }
    public string NoMonedaSigla { get; set; }

    public string NoImpuesto { get; set; }
    public string NoImpuestoSigla { get; set; }
    public string NoUnidadEntrada { get; set; }
    public string NoUnidadSalida { get; set; }

    public string NoTipoPrecio { get; set; }

    public decimal? SsPrecioVentaMinimo { get; set; }
    public decimal? SsPrecioVenta { get; set; }

    public PersonaEntity Proveedor { get; set; }
    public ArticuloStockEntity ArticuloStock { get; set; }
    public InventarioEntity Inventario { get; set; }

    public FilterEntity Filter { get; set; }

}