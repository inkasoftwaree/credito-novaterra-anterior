using System.Text.Json.Serialization;
using static Mozo.Comun.Helper.Global.Glo;

///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	21/09/2021	Created
///</history>
namespace Mozo.Model.Facturacion;

[Serializable]
public partial class CorrelativoModel : BaseModel
{
    [BasicAttr]
    [JsonPropertyName("CoCorrelativo")]
    public int? CoCorrelativo { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoLocal")]
    public int? CoLocal { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoTipoDocumento")]
    public int? CoTipoDocumento { get; set; }

    [JsonPropertyName("NuSerie")] public string NuSerie { get; set; }
    [JsonPropertyName("NuDocumento")] public int? NuDocumento { get; set; }
    [JsonPropertyName("FlDefecto")] public int? FlDefecto { get; set; }
}

public partial class CorrelativoModel
{
    [JsonPropertyName("NoLocal")] public string NoLocal { get; set; }

    [JsonPropertyName("TipoDocumentoTributario")]
    public string TipoDocumentoTributario { get; set; }

    [JsonPropertyName("TipoDocumentoTributarioSigla")]
    public string TipoDocumentoTributarioSigla { get; set; }
}