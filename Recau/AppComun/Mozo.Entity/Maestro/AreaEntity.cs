///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	26/04/2022	Created
///</history>

namespace Mozo.Entity.Maestro;

public class AreaEntity : BaseEntity
{
    public int? CoArea { get; set; }
    public int? CoEntidad { get; set; }
    public int? CoAreaPadre { get; set; }
    public string NoArea { get; set; }
    public string NoSigla { get; set; }
    public string NoDireccion { get; set; }
}