using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

using Mozo.Comun.Helper.Enu;

using static Mozo.Comun.Helper.Global.Glo;

///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	02/03/2022	Created
///</history>
namespace Mozo.Model.Urbano;

[Serializable]
public partial class DocPagoModel : BaseModel
{
    [BasicAttr][JsonPropertyName("CoProyecto")][Required(ErrorMessage = "Seleccione el Proyecto")] public int? CoProyecto { get; set; }
    [JsonPropertyName("CoCredito")][Required(ErrorMessage = "Seleccione el Credito")] public int? CoCredito { get; set; }
    [BasicAttr][JsonPropertyName("CoDocPago")] public int? CoDocPago { get; set; }
    [JsonPropertyName("CoMedioPago")][Required(ErrorMessage = "Seleccione el Medio de Pago")] public int? CoMedioPago { get; set; }
    [BasicAttr][JsonPropertyName("CoBanco")] public int? CoBanco { get; set; }
    [JsonPropertyName("FeOperacion")] public string? FeOperacion { get; set; }
    [JsonPropertyName("NuOperacion")] public string? NuOperacion { get; set; }
    [JsonPropertyName("NuOperacion2")] public string? NuOperacion2 { get; set; }

    [JsonPropertyName("SsMonto")][Required(ErrorMessage = "Ingrese el Monto")] public decimal? SsMonto { get; set; }
    [JsonPropertyName("TxDescripcion")] public string? TxDescripcion { get; set; }
}

public partial class DocPagoModel
{
    [JsonPropertyName("SsMontoDisponible")] public decimal? SsMontoDisponible { get; set; }

    [JsonPropertyName("NoMedioPago")] public string? NoMedioPago { get; set; }
    [JsonPropertyName("NoBanco")] public string? NoBanco { get; set; }
    [JsonPropertyName("NoBancoSigla")] public string? NoBancoSigla { get; set; }

    // [JsonPropertyName("NuDocumento")] public string? NuDocumento { get; set; }

    [JsonPropertyName("CoVenta")] public int? CoVenta { get; set; }
    [JsonPropertyName("CoCreditoRef")] public int? CoCreditoRef { get; set; }
    [JsonPropertyName("VentaDocPago")] public VentaDocPagoModel? VentaDocPago { get; set; }

    [JsonPropertyName("QtAnulado")] public int? QtAnulado { get; set; }
    //[JsonPropertyName("VentaDocPagoAnulado")] public VentaDocPagoModelAnulado? VentaDocPagoAnulado { get; set; }

    [JsonPropertyName("NoDocPago")]
    public string? NoDocPago
    {
        get
        {
            //INTERBANK #1236598 S/. 2569.36 - 12/01/3655
            if (CoMedioPago == EnuTipoGeneral.Contabilidad.MedioPago.Transferencias)
            {
                return NoBancoSigla + " #" + NuOperacion + (NuOperacion2.NoNulo() ? "-" + NuOperacion2 : "") + " | S/ " + SsMonto.NumFormatExcel(2) + " | F: " + FeOperacion.FechaHora();

            }
            else { return null; }

        }
    }

    [JsonPropertyName("NoDocPagoMonoSpace")]
    public string? NoDocPagoMonoSpace
    {
        get
        {
            if (CoMedioPago == EnuTipoGeneral.Contabilidad.MedioPago.Transferencias)
            {
                return NoBancoSigla.Text(5, " ") + ("#" + NuOperacion + (NuOperacion2.NoNulo() ? "-" + NuOperacion2 : "")).Text(14, " ") + "|" + ("S/ " + SsMonto.NumFormatExcel(2)).TextDerecha(11, " ") + "|" + "F: " + FeOperacion.FechaHora();

            }
            else { return null; }
        }
    }


}