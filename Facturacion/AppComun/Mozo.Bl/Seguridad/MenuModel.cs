using System.Text.Json.Serialization;

using static Mozo.Comun.Helper.Global.Glo;

namespace Mozo.Model.Seguridad;

[Serializable]
public class MenuModel : BaseModel
{
    [BasicAttr][JsonPropertyName("NuOrden")] public int? NuOrden { get; set; }
    [BasicAttr][JsonPropertyName("CoMenu")] public int? CoMenu { get; set; }
    [BasicAttr][JsonPropertyName("NoMenu")] public string NoMenu { get; set; }
    [BasicAttr][JsonPropertyName("CoPersona")] public int? CoPersona { get; set; }
    [JsonPropertyName("PaginalCol")] public List<PaginaModel> PaginalCol { get; set; }
    [JsonPropertyName("CoModulo")] public int? CoModulo { get; set; }
    [JsonPropertyName("NoModuloDescripcion")] public string NoModuloDescripcion { get; set; }
    [BasicAttr][JsonPropertyName("CoPerfil")] public int? CoPerfil { get; set; }

}