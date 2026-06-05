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
    public class ArticuloRevisionLikeModel : BaseModel
    {
        [JsonPropertyName("CoArticuloRevisionLike")] public int? CoArticuloRevisionLike { get; set; }
        [JsonPropertyName("CoArticuloRevision")] public int? CoArticuloRevision { get; set; }
        [JsonPropertyName("NuYes")] public int? NuYes { get; set; }
        [JsonPropertyName("NuNot")] public int? NuNot { get; set; }
    }
}