///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	22/05/2022	Created
///</history>

namespace Mozo.Entity.Inventario;

public class ProductoTerminadoEntity : BaseEntity
{
    public int? CoProductoTerminado { get; set; }
    public int? NuOrden { get; set; }
    public int? CoArticuloPadre { get; set; }
    public int? CoArticulo { get; set; }
    public int? QtArticulo { get; set; }
}