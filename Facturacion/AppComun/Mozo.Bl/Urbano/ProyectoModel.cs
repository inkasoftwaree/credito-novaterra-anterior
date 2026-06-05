using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

using static Mozo.Comun.Helper.Global.Glo;

///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	16/11/2021	Created
///</history>
namespace Mozo.Model.Urbano;

[Serializable]
public class ProyectoModel : BaseModel
{
    [BasicAttr]
    [JsonPropertyName("CoProyecto")]
    public int? CoProyecto { get; set; }

    [JsonPropertyName("NoProyecto")][Required(ErrorMessage = "Ingrese el Nombre del Proyecto")] public string? NoProyecto { get; set; }
    [JsonPropertyName("NoDireccion")] public string? NoDireccion { get; set; }
    [JsonPropertyName("NuPartida")] public string? NuPartida { get; set; }
    [JsonPropertyName("EtapaLst")] public List<EtapaModel>? EtapaLst { get; set; }
}