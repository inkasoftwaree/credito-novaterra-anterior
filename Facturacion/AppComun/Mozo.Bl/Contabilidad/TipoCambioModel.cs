using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

using static Mozo.Comun.Helper.Global.Glo;

///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	15/10/2021	Created
///</history>
namespace Mozo.Model.Contabilidad;

[Serializable]
public partial class TipoCambioModel : BaseModel
{
    [BasicAttr][JsonPropertyName("CoTipoCambio")] public int? CoTipoCambio { get; set; }

    [BasicAttr][JsonPropertyName("CoMoneda")][Required(ErrorMessage = "Seleccione la moneda")] public int? CoMoneda { get; set; }

    [JsonPropertyName("FeTipoCambio")][Required(ErrorMessage = "Ingrese la fecha")] public string? FeTipoCambio { get; set; }
    [JsonPropertyName("FeTipoCambioMes")] public string? FeTipoCambioMes { get; set; }

    [JsonPropertyName("FlAutomatico")] public int? FlAutomatico { get; set; }
    //public string FeTipoCambioMes { get {
    //        if (FeTipoCambio.NoNulo())
    //        {
    //            return FeTipoCambio.Substring(0, 6);
    //        }
    //        else
    //        {
    //            return null;
    //        }

    //    } }
    [JsonPropertyName("SsTipoCambioCompra")][Required(ErrorMessage = "Ingrese el precio de compra")] public decimal? SsTipoCambioCompra { get; set; }

    [JsonPropertyName("SsTipoCambioVenta")][Required(ErrorMessage = "Ingrese el precio de venta")] public decimal? SsTipoCambioVenta { get; set; }


}
public partial class TipoCambioModel
{
    [JsonPropertyName("NoMoneda")] public string? NoMoneda { get; set; }
    [JsonPropertyName("NoMonedaSigla")] public string? NoMonedaSigla { get; set; }
}