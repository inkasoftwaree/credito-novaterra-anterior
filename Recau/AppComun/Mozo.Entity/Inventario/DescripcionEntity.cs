///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	19/07/2022	Created
///</history>

namespace Mozo.Entity.Inventario;

public partial class DescripcionEntity : BaseEntity
{
    public int? CoDescripcion { get; set; }
    public int? NuOrden { get; set; }
    public string NoDescripcion { get; set; }
    public int? CoDescripcionGrupo { get; set; }
    public int? CoTipoDato { get; set; }
    public int? FlMostrar { get; set; }
}

public partial class DescripcionEntity
{
    public DescripcionGrupoEntity Grupo { get; set; }
    public int? CoFamilia { get; set; }
}