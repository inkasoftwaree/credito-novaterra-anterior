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
public partial class VentaDocPagoModel : BaseModel
{


    [BasicAttr][JsonPropertyName("CoCredito")][Required(ErrorMessage = "Seleccione el Credito")] public int? CoCredito { get; set; }

    [BasicAttr][JsonPropertyName("CoVentaDocPago")][Required(ErrorMessage = "Seleccione la Cuota")] public int? CoVentaDocPago { get; set; }

    [BasicAttr][JsonPropertyName("CoVenta")] public int? CoVenta { get; set; }

    [BasicAttr][JsonPropertyName("CoDocPago")][Required(ErrorMessage = "Seleccione la Venta")] public int? CoDocPago { get; set; }

}
//public class VentaDocPagoModelAnulado
//{

//    [BasicAttr][JsonPropertyName("CoCredito")][Required(ErrorMessage = "Seleccione el Credito")] public int? CoCredito { get; set; }

//    [BasicAttr][JsonPropertyName("CoVentaDocPagoAnulado")] public int? CoVentaDocPagoAnulado { get; set; }

//    [BasicAttr][JsonPropertyName("CoVenta")] public int? CoVenta { get; set; }

//    [BasicAttr][JsonPropertyName("CoDocPago")][Required(ErrorMessage = "Seleccione la Venta")] public int? CoDocPago { get; set; }



//}