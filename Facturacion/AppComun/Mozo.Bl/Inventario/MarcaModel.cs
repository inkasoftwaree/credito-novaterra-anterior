using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

using static Mozo.Comun.Helper.Global.Glo;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	09/08/2022	Created
///</history>
namespace Mozo.Model.Inventario
{
    [Serializable()]
    public class MarcaModel : BaseModel
    {
        [BasicAttr][JsonPropertyName("CoMarca")] public int? CoMarca { get; set; }
        [BasicAttr][JsonPropertyName("NuOrden")][Required(ErrorMessage = "Ingrese el Número de Orden")] public int? NuOrden { get; set; }
        [JsonPropertyName("NoMarca")][Required(ErrorMessage = "Ingrese el nombre de la Marca")] public string? NoMarca { get; set; }
        [JsonPropertyName("TxDescripcion")] public string? TxDescripcion { get; set; }
    }
}