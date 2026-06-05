using System.Text.Json.Serialization;

using Mozo.Model.Maestro;

using static Mozo.Comun.Helper.Global.Glo;

///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	16/03/2022	Created
///</history>
namespace Mozo.Model.Empresa;

[Serializable]
public partial class EquipoModel : BaseModel
{
    [BasicAttr]
    [JsonPropertyName("CoEquipo")]
    public int? CoEquipo { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoPersona")]
    public int? CoPersona { get; set; }

    [JsonPropertyName("NoExtracto")] public string NoExtracto { get; set; }
}

public partial class EquipoModel
{


    [JsonPropertyName("Persona")] public PersonaModel Persona { get; set; }





}