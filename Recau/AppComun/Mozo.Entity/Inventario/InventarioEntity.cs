///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	21/09/2021	Created
///</history>
namespace Mozo.Entity.Inventario;
public partial class InventarioEntity : BaseEntity
{
    public int? CoInventario { get; set; }

    public int? CoCompra { get; set; }

    public int? CoCompraDetalle { get; set; }
    public int? CoArticulo { get; set; }

    public int? QtUnidadEntrada { get; set; }
    public int? QtUnidadSalida { get; set; }
    public int? QtUnidadSalidaVenta { get; set; }

    public int? CoLocal { get; set; }
    public int? CoAlmacen { get; set; }

    public string NoSerie { get; set; }
}
public partial class InventarioEntity
{
    public string NoLocal { get; set; }
    public string NoAlmacen { get; set; }

}