using System.Text.Json.Serialization;
using static Mozo.Comun.Helper.Global.Glo;

///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	05/02/2022	Created
///</history>
namespace Mozo.Model.Urbano;

[Serializable]
public partial class CuotaDetalleModel : BaseModel
{
    [BasicAttr][JsonPropertyName("CoProyecto")] public int? CoProyecto { get; set; }

    [BasicAttr][JsonPropertyName("CoCredito")] public int? CoCredito { get; set; }

    [BasicAttr][JsonPropertyName("CoCuota")] public int? CoCuota { get; set; }

    [BasicAttr][JsonPropertyName("CoCuotaDetalle")] public int? CoCuotaDetalle { get; set; }

    [BasicAttr][JsonPropertyName("CoTipoCuotaDetalle")] public int? CoTipoCuotaDetalle { get; set; }

    [BasicAttr][JsonPropertyName("CoDocPagoCuotaDetalle")] public int? CoDocPagoCuotaDetalle { get; set; }

    [JsonPropertyName("SsCuotaDetallePago")] public decimal? SsCuotaDetallePago { get; set; }

    [JsonPropertyName("SsMora")] public decimal? SsMora { get; set; }
    [JsonPropertyName("SsSaldoCapital")] public decimal? SsSaldoCapital { get; set; }
}

public partial class CuotaDetalleModel
{
    #region Property Query Fields

    [JsonPropertyName("DocCuotaDetalle")] public DocPagoModel DocCuotaDetalle { get; set; }

    #endregion 
    #region Property Query Fields
    [JsonPropertyName("NoTipoCuotaDetalle")] public string NoTipoCuotaDetalle { get; set; }
    [JsonPropertyName("QtCuotaDetalle")] public int? QtCuotaDetalle { get; set; }
    [JsonPropertyName("QtAbonoDetalle")] public int? QtAbonoDetalle { get; set; }

    #endregion






}