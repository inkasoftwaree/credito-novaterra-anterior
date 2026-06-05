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
namespace Mozo.Model.Inventario;

[Serializable]
public class LoteModel : BaseModel
{
    [BasicAttr]
    [JsonPropertyName("CoLote")]
    public int? CoLote { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoInventarioCab")]
    public int? CoInventarioCab { get; set; }

    [JsonPropertyName("NoLote")] public string NoLote { get; set; }
    [JsonPropertyName("FeVencimiento")] public string FeVencimiento { get; set; }
    [JsonPropertyName("QtArticulo")] public int? QtArticulo { get; set; }
}