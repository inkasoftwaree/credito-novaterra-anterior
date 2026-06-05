using System.Text.Json.Serialization;

using static Mozo.Comun.Helper.Global.Glo;

namespace Mozo.Model.Maestro;

[Serializable]
public class TipoGeneralModel : BaseModel
{
    [JsonPropertyName("TxDescripcion")] public string TxDescripcion { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoTipo")]
    public int? CoTipo { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoModulo")]
    public int? CoModulo { get; set; }

    [JsonPropertyName("NoTipo")] public string NoTipo { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoGrupo")]
    public int? CoGrupo { get; set; }

    //[JsonPropertyName("CoModulo")] public int? CoModulo { get; set; }

    [JsonPropertyName("NoSigla")] public string NoSigla { get; set; }

    [BasicAttr]
    [JsonPropertyName("FlDefault")]
    public int? FlDefault { get; set; }

    [JsonPropertyName("NuOrden")] public int? NuOrden { get; set; }
}