///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	23/06/2022	Created
///</history>

namespace Mozo.Entity.Maestro;

public partial class PersonaDescendienteEntity : BaseEntity
{
    public int? CoPersonaDescendiente { get; set; }
    public int? CoTipoDescendiente { get; set; }
    public int? CoPersonaPadre { get; set; }
    public int? CoPersonaHijo { get; set; }
}

public partial class PersonaDescendienteEntity
{
    public string NoTipoDescendiente { get; set; }
    public PersonaEntity Persona { get; set; }
}