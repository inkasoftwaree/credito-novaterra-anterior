using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

using static Mozo.Comun.Helper.Global.Glo;

///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	21/09/2021	Created
///</history>
namespace Mozo.Model.Inventario;

[Serializable]
public partial class AlmacenModel : BaseModel
{
    [BasicAttr][JsonPropertyName("CoAlmacen")] public int? CoAlmacen { get; set; }
    [JsonPropertyName("NoAlmacen")][Required(ErrorMessage = "Ingrese nombre de Almacen")] public string? NoAlmacen { get; set; }
    [BasicAttr][JsonPropertyName("CoLocal")][Required(ErrorMessage = "Seleccione el Local")] public int? CoLocal { get; set; }
    [BasicAttr][JsonPropertyName("FlPrincipal")] public int? FlPrincipal { get; set; }
}
public partial class AlmacenModel
{
    [JsonPropertyName("NoLocal")] public string? NoLocal { get; set; }

    [JsonPropertyName("NoLocalAndAlmacen")]
    public string? NoLocalAndAlmacen
    {
        get
        {
            return NoLocal + " - " + NoAlmacen;
        }
    }
}