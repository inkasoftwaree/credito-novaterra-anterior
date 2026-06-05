using System.ComponentModel.DataAnnotations;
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
    [JsonPropertyName("CoCorrelativo")] public int? CoCorrelativo { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoLocal")][Required(ErrorMessage = "Seleccione el Local")] public int? CoLocal { get; set; }

    [BasicAttr][JsonPropertyName("CoTipoDocumento")][Required(ErrorMessage = "Seleccione el Tipo de Documento")] public int? CoTipoDocumento { get; set; }

    [JsonPropertyName("NuDocumento")][Required(ErrorMessage = "Ingreser el número de documento")] public int? NuDocumento { get; set; }

    [JsonPropertyName("NuSerie")][Required(ErrorMessage = "Ingreser la Serie")] public string? NuSerie { get; set; }

    [JsonPropertyName("FlDefecto")] public int? FlDefecto { get; set; }
}

public partial class CorrelativoModel
{
    [JsonPropertyName("NoTipoDocumentoTributario")] public string? NoTipoDocumentoTributario { get; set; }
    [JsonPropertyName("NoTipoDocumentoTributarioSigla")] public string? NoTipoDocumentoTributarioSigla { get; set; }
    [JsonPropertyName("NoLocal")] public string? NoLocal { get; set; }
}