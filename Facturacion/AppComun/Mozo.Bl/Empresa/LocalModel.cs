using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

using static Mozo.Comun.Helper.Global.Glo;

///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	16/11/2018	Created
///</history>
namespace Mozo.Model.Empresa;

[Serializable]
public class LocalModel : BaseModel
{
    [JsonPropertyName("NoDireccion")] public string? NoDireccion { get; set; }
    [BasicAttr][JsonPropertyName("CoLocal")] public int? CoLocal { get; set; }
    [JsonPropertyName("NoLocal")][Required(ErrorMessage = "Ingrese nombre del Local")] public string? NoLocal { get; set; }
    [JsonPropertyName("NoCodigoPostal")] public string? NoCodigoPostal { get; set; }
}