using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

using static Mozo.Comun.Helper.Global.Glo;

namespace Mozo.Model;

public class TelCorModel : BaseModel
{
    [BasicAttr][JsonPropertyName("CoTelCor")] public int? CoTelCor { get; set; }
    [BasicAttr][JsonPropertyName("CoTipo")][Required(ErrorMessage = "Ingrese Tipo")] public int? CoTipo { get; set; }
    [JsonPropertyName("NoTipo")] public string? NoTipo { get; set; }
    [BasicAttr][JsonPropertyName("CoClasificacion")][Required(ErrorMessage = "Ingrese Clasificación")] public int? CoClasificacion { get; set; }
    [JsonPropertyName("NoTelCor")][Required(ErrorMessage = "Ingrese información")] public string? NoTelCor { get; set; }
    [BasicAttr][JsonPropertyName("CoPersona")][Required(ErrorMessage = "Ingrese Persona")] public int? CoPersona { get; set; }
    [BasicAttr][JsonPropertyName("CoOrigen")][Required(ErrorMessage = "Ingrese Origen")] public int? CoOrigen { get; set; }
    [BasicAttr][JsonPropertyName("FlWhatsapp")] public int? FlWhatsapp { get; set; }
    [BasicAttr][JsonPropertyName("FlTelegram")] public int? FlTelegram { get; set; }
}