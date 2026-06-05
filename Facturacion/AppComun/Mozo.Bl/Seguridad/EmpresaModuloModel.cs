using System.Text.Json.Serialization;

using static Mozo.Comun.Helper.Global.Glo;

namespace Mozo.Model.Seguridad;

[Serializable]
public class EmpresaModuloModel : BaseModel
{
    [BasicAttr][JsonPropertyName("NuOrden")] public int? NuOrden { get; set; }
    [BasicAttr][JsonPropertyName("CoModulo")] public int? CoModulo { get; set; }
    [JsonPropertyName("NoModuloDescripcion")] public string NoModuloDescripcion { get; set; }
    [JsonPropertyName("FlOnlyTypeMasterTable")] public int? FlOnlyTypeMasterTable { get; set; }
}