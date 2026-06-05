using System.Text.Json.Serialization;

using static Mozo.Comun.Helper.Global.Glo;

namespace Mozo.Model.Seguridad;

[Serializable]
public class PerfilPrivilegioModel : BaseModel
{
    [BasicAttr]
    [JsonPropertyName("CoMenu")]
    public int? CoMenu { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoPaginaPadre")]
    public int? CoPaginaPadre { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoPerfil")]
    public int? CoPerfil { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoPagina")]
    public int? CoPagina { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoModulo")]
    public int? CoModulo { get; set; }
}