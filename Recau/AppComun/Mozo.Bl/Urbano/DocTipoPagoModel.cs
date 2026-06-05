using System.Text.Json.Serialization;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	02/12/2022	Created
///</history>
namespace Mozo.Model.Urbano
{
    [Serializable()]
    public partial class DocTipoPagoModel : BaseModel
    {
        [JsonPropertyName("CoDocTipoPago")] public int? CoDocTipoPago { get; set; }
        [JsonPropertyName("CoDocPago")] public int? CoDocPago { get; set; }
        [JsonPropertyName("CoTipoPago")] public int? CoTipoPago { get; set; }
        [JsonPropertyName("NuTipoPago")] public int? NuTipoPago { get; set; }
    }

    public partial class DocTipoPagoModel 
    {
        [JsonPropertyName("NoTipoPago")] public string? NoTipoPago { get; set; }
    }
}