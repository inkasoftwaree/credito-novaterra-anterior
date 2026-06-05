using System.Text.Json.Serialization;

using static Mozo.Comun.Helper.Global.Glo;

///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	10/04/2022	Created
///</history>
namespace Mozo.Model.Empresa;

[Serializable]
public class ImagenWebModel : BaseModel
{
    [BasicAttr]
    [JsonPropertyName("CoImagenWeb")]
    public int? CoImagenWeb { get; set; }

    [JsonPropertyName("NoImagenWeb")] public string NoImagenWeb { get; set; }
    [JsonPropertyName("TxDescripcion")] public string TxDescripcion { get; set; }

    [BasicAttr]
    [JsonPropertyName("NuAncho")]
    public int? NuAncho { get; set; }

    [BasicAttr]
    [JsonPropertyName("NuLargo")]
    public int? NuLargo { get; set; }
}