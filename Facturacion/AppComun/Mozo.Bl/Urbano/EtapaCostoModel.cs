using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

using static Mozo.Comun.Helper.Global.Glo;

///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	21/12/2021	Created
///</history>
namespace Mozo.Model.Urbano;

[Serializable]
public class EtapaCostoModel : BaseModel
{
    [BasicAttr]
    [JsonPropertyName("CoProyecto")]
    [Required(ErrorMessage = "Seleccione el Proyecto")]
    public int? CoProyecto { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoEtapa")]
    [Required(ErrorMessage = "Seleccione la Etapa")]
    public int? CoEtapa { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoEtapaCosto")]
    public int? CoEtapaCosto { get; set; }

    [JsonPropertyName("NoCaracteristica")][Required(ErrorMessage = "Ingrese la Caracteristica")] public string? NoCaracteristica { get; set; }
    [JsonPropertyName("SsCosto")][Required(ErrorMessage = "Ingrese el Monto")] public decimal? SsCosto { get; set; }
    [JsonPropertyName("NoColor")] public string? NoColor { get; set; }
}