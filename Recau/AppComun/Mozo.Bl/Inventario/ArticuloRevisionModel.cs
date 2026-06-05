using System.Text.Json.Serialization;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	12/08/2022	Created
///</history>
namespace Mozo.Model.Inventario
{
    [Serializable()]
    public class ArticuloRevisionModel : BaseModel
    {
        [JsonPropertyName("CoArticulo")] public int? CoArticulo { get; set; }
        [JsonPropertyName("CoArticuloRevision")] public int? CoArticuloRevision { get; set; }
        [JsonPropertyName("CoCliente")] public int? CoCliente { get; set; }
        [JsonPropertyName("TxRevision")] public string TxRevision { get; set; }
        [JsonPropertyName("NoPros")] public string NoPros { get; set; }
        [JsonPropertyName("NoCons")] public string NoCons { get; set; }
        [JsonPropertyName("NuEstrella")] public int? NuEstrella { get; set; }
    }
}