using System.ComponentModel.DataAnnotations;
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
public partial class CuotaVentaModel : BaseModel
{
    [BasicAttr][JsonPropertyName("CoProyecto")][Required(ErrorMessage = "Seleccione el Proyecto")] public int? CoProyecto { get; set; }

    [BasicAttr][JsonPropertyName("CoCredito")][Required(ErrorMessage = "Seleccione el Credito")] public int? CoCredito { get; set; }

    [BasicAttr][JsonPropertyName("CoCuota")][Required(ErrorMessage = "Seleccione la Cuota")] public int? CoCuota { get; set; }

    [BasicAttr][JsonPropertyName("CoCuotaVenta")] public int? CoCuotaVenta { get; set; }


    [JsonPropertyName("SsMonto")][Required(ErrorMessage = "Ingrese el Monto")] public decimal? SsMonto { get; set; }

    [BasicAttr][JsonPropertyName("CoVenta")][Required(ErrorMessage = "Seleccione la Venta")] public int? CoVenta { get; set; }

}
public partial class CuotaVentaModel
{








}