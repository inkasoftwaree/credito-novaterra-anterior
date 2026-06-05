///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	31/03/2022	Created
///</history>

namespace Mozo.Entity.Empresa;

public class EstadisticaEntity : BaseEntity
{
    public int? CoEstadistica { get; set; }
    public int? CoGrupo { get; set; }
    public string NoGrupo { get; set; }
    public string NoVariable { get; set; }
    public int? NuValor { get; set; }
}