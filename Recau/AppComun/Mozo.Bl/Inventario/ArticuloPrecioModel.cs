using System.Text.Json.Serialization;
using static Mozo.Comun.Helper.Global.Glo;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	18/09/2022	Created
///</history>
namespace Mozo.Model.Inventario
{
    [Serializable()]
    public partial class ArticuloPrecioModel : BaseModel
    {
        [BasicAttr][JsonPropertyName("CoArticuloPrecio")] public int? CoArticuloPrecio { get; set; }
        [BasicAttr][JsonPropertyName("CoTipoPrecio")] public int? CoTipoPrecio { get; set; }

        [BasicAttr][JsonPropertyName("CoArticulo")] public int? CoArticulo { get; set; }
        [JsonPropertyName("PqMargen")] public decimal? PqMargen { get; set; }

    }
    public partial class ArticuloPrecioModel
    {
        [JsonPropertyName("NoTipoPrecio")] public string NoTipoPrecio { get; set; }
        [JsonPropertyName("SsPrecio")] public decimal? SsPrecio { get; set; }
        [JsonPropertyName("FlDefault")] public int? FlDefault { get; set; }

    }
}