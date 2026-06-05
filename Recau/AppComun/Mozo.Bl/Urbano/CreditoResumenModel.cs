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
public partial class CreditoResumenModel : BaseModel
{
    [JsonPropertyName("SsCuotaPago")] public decimal? SsCuotaPago { get; set; }
    [JsonPropertyName("SsInteresPago")] public decimal? SsInteresPago { get; set; }
    [JsonPropertyName("SsAmortizacionPago")] public decimal? SsAmortizacionPago { get; set; }
    [JsonPropertyName("SsAbonoPago")] public decimal? SsAbonoPago { get; set; }
    [JsonPropertyName("SsMoraPago")] public decimal? SsMoraPago { get; set; }
    [JsonPropertyName("QtCuotaPago")] public int? QtCuotaPago { get; set; }
    [JsonPropertyName("QtCuotaVencido")] public int? QtCuotaVencido { get; set; }

}
