///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	22/05/2022	Created
///</history>

namespace Mozo.Entity.Inventario;

public class ArticuloImagenEntity : BaseEntity
{
    public int? CoArticulo { get; set; }
    public int? CoArticuloImagen { get; set; }
    public int? NuOrden { get; set; }
    public string TxDescripcion { get; set; }
    public string NoUrl { get; set; }
    public int? CoTipoArticuloImagen { get; set; }
}