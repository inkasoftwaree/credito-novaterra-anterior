///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	21/09/2021	Created
///</history>

namespace Mozo.Entity.Inventario;

public partial class InventarioVentaEntity : BaseEntity
{
    public int? CoInventario { get; set; }
    public int? CoInventarioVenta { get; set; }
    public string NoSerie { get; set; }
    public int? CoVenta { get; set; }
    public int? CoVentaDetalle { get; set; }
    public int? CoArticulo { get; set; }
    public decimal PqUnidadEntrada { get; set; }
    public int? QtUnidadSalidaVenta { get; set; }
}
