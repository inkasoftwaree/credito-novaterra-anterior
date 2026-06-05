using System.ComponentModel;
using System.Text.Json.Serialization;

namespace Mozo.Model;

[Serializable]
public class ArchivoModel
{
    [JsonPropertyName("NoPrefijoArchivo")] public string NoPrefijoArchivo { get; set; }
    [JsonPropertyName("NoArchivo")] public string NoArchivo { get; set; }
    [JsonPropertyName("NoExtension")] public string NoExtension { get; set; }
    [JsonPropertyName("NuTamano")] public int? NuTamano { get; set; }
    [JsonPropertyName("BlArchivo")] public byte[] BlArchivo { get; set; }


    [Description("Nombre del archivo con ubicación completa en el disco")]
    [JsonPropertyName("NoRutaCompleta")]
    public string NoRutaCompleta { get; set; }


    [Description("Nombre del archivo con la extensión")]
    public string NoArchivoConExtension => NoArchivo != null ? string.Concat(NoArchivo, ".", NoExtension) : null;
}