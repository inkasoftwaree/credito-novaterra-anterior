///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	27/04/2022	Created
///</history>

namespace Mozo.Entity.Maestro;

public class CargoEntity : BaseEntity
{
    public int? CoCargo { get; set; }
    public int? CoEntidad { get; set; }
    public string NoCargo { get; set; }
    public string NoSigla { get; set; }
}