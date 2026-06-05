
using Mozo.Entity.Maestro;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	16/03/2022	Created
///</history>
namespace Mozo.Entity.Empresa;

public partial class EquipoEntity : BaseEntity
{
    public int? CoEquipo { get; set; }
    public int? CoPersona { get; set; }
    public string NoExtracto { get; set; }
}

public partial class EquipoEntity
{
    public PersonaEntity Persona { get; set; }
}