using System.Text.Json.Serialization;

using static Mozo.Comun.Helper.Global.Glo;

namespace Mozo.Model.Maestro;

[Serializable]
public class ParametroModel : BaseModel
{
    //int? 
    [BasicAttr]
    [JsonPropertyName("CoModuloParametro")]
    public int? CoModuloParametro { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoParametro")]
    public int? CoParametro { get; set; }

    [BasicAttr]
    [JsonPropertyName("NoCampo")]
    public string NoCampo { get; set; }

    [BasicAttr]
    [JsonPropertyName("NuOrden")]
    public int? NuOrden { get; set; }

    [JsonPropertyName("NoValor")] public string NoValor { get; set; }
    [JsonPropertyName("TxDescripcion")] public string TxDescripcion { get; set; }
    [JsonPropertyName("NoSigla")] public string NoSigla { get; set; }

    [JsonPropertyName("CoModulo")] public int? CoModulo { get; set; }
}