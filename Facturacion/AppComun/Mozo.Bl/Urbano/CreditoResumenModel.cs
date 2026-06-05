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
    [JsonPropertyName("SsAmortizacionPagoCredito")] public decimal? SsAmortizacionPagoCredito { get; set; }
    [JsonPropertyName("SsInteresPagoCredito")] public decimal? SsInteresPagoCredito { get; set; }
    [JsonPropertyName("SsMoraPagoCredito")] public decimal? SsMoraPagoCredito { get; set; }
    [JsonPropertyName("QtCuotaPago")] public int? QtCuotaPago { get; set; }
    [JsonPropertyName("QtCuotaVencio")] public int? QtCuotaVencio { get; set; }
}
public partial class CreditoResumenModel
{


}
