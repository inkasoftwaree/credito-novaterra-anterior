///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	19/07/2022	Created
///</history>

namespace Mozo.Entity.Inventario;

public partial class ArticuloDescripcionEntity : BaseEntity
{
    public int? CoArticuloDescripcion { get; set; }
    public int? CoArticulo { get; set; }
    public int? CoDescripcion { get; set; }
    public string NoArticuloDescripcion { get; set; }
}

public partial class ArticuloDescripcionEntity
{
    public DescripcionGrupoEntity Grupo { get; set; }
    public DescripcionEntity Descripcion { get; set; }

    public int? CoFamilia { get; set; }
}