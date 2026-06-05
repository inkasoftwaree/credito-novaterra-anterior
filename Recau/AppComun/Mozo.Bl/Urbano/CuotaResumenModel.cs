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
    [JsonPropertyName("SsCuotaPago")] public decimal? SsCuotaPago { get; set; }
    [JsonPropertyName("SsInteresPago")] public decimal? SsInteresPago { get; set; }
    [JsonPropertyName("SsAmortizacionPago")] public decimal? SsAmortizacionPago { get; set; }
    [JsonPropertyName("SsAbonoPago")] public decimal? SsAbonoPago { get; set; }
    [JsonPropertyName("SsMoraPago")] public decimal? SsMoraPago { get; set; }
    [JsonPropertyName("FlPago")] public int? FlPago { get; set; }
    [JsonPropertyName("FlVencio")] public int? FlVencio { get; set; }
    [JsonPropertyName("FePago")] public string FePago { get; set; }
    [JsonPropertyName("QtDiaVencimiento")] public int? QtDiaVencimiento { get; set; }
}
