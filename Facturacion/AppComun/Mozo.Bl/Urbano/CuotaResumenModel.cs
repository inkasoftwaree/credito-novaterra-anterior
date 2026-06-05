using System.Text.Json.Serialization;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	16/11/2021	Created
///</history>
namespace Mozo.Model.Urbano;

[Serializable]
public class CuotaResumenModel : BaseModel
{
    [JsonPropertyName("SsAmortizacionPagoCuota")] public decimal? SsAmortizacionPagoCuota { get; set; }
    [JsonPropertyName("SsInteresPagoCuota")] public decimal? SsInteresPagoCuota { get; set; }
    [JsonPropertyName("SsMoraPagoCuota")] public decimal? SsMoraPagoCuota { get; set; }
    [JsonPropertyName("FlPago")] public int? FlPago { get; set; }
    [JsonPropertyName("FlVencio")] public int? FlVencio { get; set; }
    //[JsonPropertyName("FePago")] public string? FePago { get; set; }
    [JsonPropertyName("QtDiaVencimiento")] public int? QtDiaVencimiento { get; set; }
}
