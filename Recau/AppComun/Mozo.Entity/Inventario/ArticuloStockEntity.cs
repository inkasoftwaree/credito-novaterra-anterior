///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	04/10/2021	Created
///</history>

namespace Mozo.Entity.Inventario;

public partial class ArticuloStockEntity : BaseEntity
{
    public int? CoArticuloStock { get; set; }
    public int? CoArticulo { get; set; }
    public int? CoAlmacen { get; set; }
    public int? CoLocal { get; set; }
    public int? QtInicial { get; set; }
    public int? QtMaxima { get; set; }
    public int? QtMinima { get; set; }

    public string NoLocal { get; set; }
    public string NoAlmacen { get; set; }
    public int? FlDefault { get; set; }
}

public partial class ArticuloStockEntity
{
    public string NoLocalAndAlmacen { get; set; }
}