///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	19/07/2022	Created
///</history>

namespace Mozo.Entity.Inventario;

public partial class DescripcionGrupoEntity : BaseEntity
{
    public int? CoDescripcionGrupo { get; set; }
    public int? CoTipo { get; set; }
    public int? CoFamilia { get; set; }
    public int? NuOrden { get; set; }
    public string NoGrupo { get; set; }
}

public partial class DescripcionGrupoEntity
{
    public string NoTipo { get; set; }
    public string NoFamilia { get; set; }
}