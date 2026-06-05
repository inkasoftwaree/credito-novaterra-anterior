using System.Text.Json.Serialization;

using static Mozo.Comun.Helper.Global.Glo;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	06/10/2022	Created
///</history>
namespace Mozo.Model
{
    [Serializable()]
    public partial class SocialModel : BaseModel
    {
        [BasicAttr][JsonPropertyName("CoSocial")] public int? CoSocial { get; set; }
        [BasicAttr][JsonPropertyName("CoPersona")] public int? CoPersona { get; set; }
        [BasicAttr][JsonPropertyName("CoOrigen")] public int? CoOrigen { get; set; }
        [BasicAttr][JsonPropertyName("CoTipo")] public int? CoTipo { get; set; }
        [JsonPropertyName("NoUrl")] public string NoUrl { get; set; }
    }
    public partial class SocialModel
    {
        [JsonPropertyName("NoTipo")] public string NoTipo { get; set; }
        [JsonPropertyName("NoIcono")] public string NoIcono { get; set; }
    }
}