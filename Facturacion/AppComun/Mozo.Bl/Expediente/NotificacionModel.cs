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
public class NotificacionModel : BaseModel
{
    [BasicAttr]
    [JsonPropertyName("CoExpediente")]
    public int? CoExpediente { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoNotificacion")]
    public int? CoNotificacion { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoDocumento")]
    public int? CoDocumento { get; set; }

    [JsonPropertyName("TxDescripcion")] public string TxDescripcion { get; set; }
    [JsonPropertyName("BlNotificacion")] public string BlNotificacion { get; set; }
    [JsonPropertyName("FeNotificacion")] public string FeNotificacion { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoNotificado")]
    public int? CoNotificado { get; set; }

    [JsonPropertyName("NoVinculo")] public string NoVinculo { get; set; }
    [JsonPropertyName("Archivo")] public ArchivoModel Archivo { get; set; }

    [JsonPropertyName("NoNotificado")] public string NoNotificado { get; set; }

    [BasicAttr]
    [JsonPropertyName("NuDocumento")]
    public int? NuDocumento { get; set; }

    [BasicAttr]
    [JsonPropertyName("NuAnnoDocumento")]
    public int? NuAnnoDocumento { get; set; }

    [BasicAttr]
    [JsonPropertyName("NuNotificacion")]
    public int? NuNotificacion { get; set; }

    [BasicAttr]
    [JsonPropertyName("NuAnno")]
    public int? NuAnno { get; set; }
}