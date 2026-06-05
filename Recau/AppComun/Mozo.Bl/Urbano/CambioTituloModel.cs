using System.Text.Json.Serialization;
using static Mozo.Comun.Helper.Global.Glo;

///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	02/03/2022	Created
///</history>
namespace Mozo.Model.Urbano;

[Serializable]
public partial class CambioTituloModel : BaseModel
{
    [BasicAttr]
    [JsonPropertyName("CoProyecto")]
    public int? CoProyecto { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoCredito")]
    public int? CoCredito { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoCambioTitulo")]
    public int? CoCambioTitulo { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoClienteAntes")]
    public int? CoClienteAntes { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoDocumentoTributarioAntes")]
    public int? CoDocumentoTributarioAntes { get; set; }

    [BasicAttr]
    [JsonPropertyName("FeDocumentoAntes")]
    public string FeDocumentoAntes { get; set; }

    [BasicAttr]
    [JsonPropertyName("NuDocumentoAntes")]
    public string NuDocumentoAntes { get; set; }


    [BasicAttr]
    [JsonPropertyName("CoClienteDespues")]
    public int? CoClienteDespues { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoDocumentoTributarioDespues")]
    public int? CoDocumentoTributarioDespues { get; set; }

    [BasicAttr]
    [JsonPropertyName("FeDocumentoDespues")]
    public string FeDocumentoDespues { get; set; }

    [BasicAttr]
    [JsonPropertyName("NuDocumentoDespues")]
    public string NuDocumentoDespues { get; set; }

    [JsonPropertyName("CoEtapa")] public int? CoEtapa { get; set; }
}

public partial class CambioTituloModel
{
    [JsonPropertyName("NoClienteAntes")] public string? NoClienteAntes { get; set; }
    [JsonPropertyName("NoTipoDocumentoTributarioAntes")] public string? NoTipoDocumentoTributarioAntes { get; set; }
    [JsonPropertyName("NoClienteDespues")] public string? NoClienteDespues { get; set; }
    [JsonPropertyName("NoTipoDocumentoTributarioDespues")] public string? NoTipoDocumentoTributarioDespues { get; set; }





}