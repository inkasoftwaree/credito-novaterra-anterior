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
public class ExpedienteModel : BaseModel
{
    [BasicAttr]
    [JsonPropertyName("CoTabExpediente")]
    public int? CoTabExpediente { get; set; }

    [JsonPropertyName("NoResponsable")] public string NoResponsable { get; set; }
    [JsonPropertyName("NoMateria")] public string NoMateria { get; set; }
    [JsonPropertyName("NoSubMateria")] public string NoSubMateria { get; set; }
    [JsonPropertyName("NoEstado")] public string NoEstado { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoExpediente")]
    public int? CoExpediente { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoMateria")]
    public int? CoMateria { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoSubMateria")]
    public int? CoSubMateria { get; set; }

    [BasicAttr]
    [JsonPropertyName("NuExpediente")]
    public int? NuExpediente { get; set; }

    [BasicAttr]
    [JsonPropertyName("NuAnno")]
    public int? NuAnno { get; set; }

    [JsonPropertyName("FeExpediente")] public string FeExpediente { get; set; }
    [JsonPropertyName("TxDescripcion")] public string TxDescripcion { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoEstado")]
    public int? CoEstado { get; set; }


    [BasicAttr]
    [JsonPropertyName("CoArea")]
    public int? CoArea { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoResponsable")]
    public int? CoResponsable { get; set; }

    [BasicAttr]
    [JsonPropertyName("FlVisualiza")]
    public int? FlVisualiza { get; set; }

    [JsonPropertyName("NoArea")] public string NoArea { get; set; }
    [JsonPropertyName("NoAreaSigla")] public string NoAreaSigla { get; set; }
}