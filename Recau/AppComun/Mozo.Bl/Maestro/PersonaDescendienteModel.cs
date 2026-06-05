using System.Text.Json.Serialization;
using static Mozo.Comun.Helper.Global.Glo;

///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	23/06/2022	Created
///</history>
namespace Mozo.Model.Maestro;

[Serializable]
public partial class PersonaDescendienteModel : BaseModel
{
    [BasicAttr]
    [JsonPropertyName("CoPersonaDescendiente")]
    public int? CoPersonaDescendiente { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoTipoDescendiente")]
    public int? CoTipoDescendiente { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoPersonaPadre")]
    public int? CoPersonaPadre { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoPersonaHijo")]
    public int? CoPersonaHijo { get; set; }
}

public partial class PersonaDescendienteModel
{
    [JsonPropertyName("NoTipoDescendiente")]
    public string NoTipoDescendiente { get; set; }

    [JsonPropertyName("Persona")] public PersonaModel Persona { get; set; }
}