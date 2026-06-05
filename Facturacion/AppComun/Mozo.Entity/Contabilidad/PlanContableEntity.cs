///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	01/10/2021	Created
///</history>

namespace Mozo.Entity.Contabilidad;

public class PlanContableEntity : BaseEntity
{
    public int? CoPlanContable { get; set; }
    public int? CoElemento { get; set; }
    public string CoCuenta { get; set; }
    public string NoCuenta { get; set; }
    public int? CoTipoCuenta { get; set; }
}