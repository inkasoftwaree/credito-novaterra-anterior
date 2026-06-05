using System.Text.Json.Serialization;

using static Mozo.Comun.Helper.Global.Glo;

///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	10-04-2020	Created
///</history>
namespace Mozo.Model.Expediente;

[Serializable]
public class DocumentoModel : BaseModel
{
    // [JsonPropertyName("NoTipoDocumento")] public string NoTipoDocumento { get; set; }
    [BasicAttr]
    [JsonPropertyName("NuDocumento")]
    public int? NuDocumento { get; set; }

    [BasicAttr]
    [JsonPropertyName("NuAnno")]
    public int? NuAnno { get; set; }

    [JsonPropertyName("FeDocumento")] public string FeDocumento { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoExpediente")]
    public int? CoExpediente { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoDocumento")]
    public int? CoDocumento { get; set; }

    //[JsonPropertyName("FeDocumento")] public string FeDocumento { get; set; }
    [BasicAttr]
    [JsonPropertyName("CoTipoDocumento")]
    public int? CoTipoDocumento { get; set; }

    [JsonPropertyName("TxAsunto")] public string TxAsunto { get; set; }

    [JsonPropertyName("Archivo")] public ArchivoModel Archivo { get; set; }

    [JsonPropertyName("NotificacionCol")] public List<NotificacionModel> NotificacionCol { get; set; }
}