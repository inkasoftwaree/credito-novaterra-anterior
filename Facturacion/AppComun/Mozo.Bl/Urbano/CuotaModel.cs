using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

using Mozo.Comun.Helper.Enu;
using Mozo.Model.Maestro;

using static Mozo.Comun.Helper.Global.Glo;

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
public partial class CuotaModel : BaseModel
{
    [BasicAttr][JsonPropertyName("CoProyecto")][Required(ErrorMessage = "Seleccione el Proyecto")] public int? CoProyecto { get; set; }
    [BasicAttr][JsonPropertyName("CoCredito")][Required(ErrorMessage = "Seleccione el Credito")] public int? CoCredito { get; set; }
    [BasicAttr][JsonPropertyName("CoCuotaProceso")][Required(ErrorMessage = "Seleccione el Cuota Proceso")] public int? CoCuotaProceso { get; set; }

    [BasicAttr][JsonPropertyName("CoCuota")] public int? CoCuota { get; set; }
    [BasicAttr][JsonPropertyName("CoCuotaAnterior")] public int? CoCuotaAnterior { get; set; }

    [BasicAttr][JsonPropertyName("NuPeriodo")] public int? NuPeriodo { get; set; }

    [JsonPropertyName("CoTipoCuota")][Required(ErrorMessage = "Seleccione el Tipo de Cuota")] public int? CoTipoCuota { get; set; }

    [Range(1, double.MaxValue, ErrorMessage = "El Monto debe ser Mayor que cero")][JsonPropertyName("SsAmortizacion")][Required(ErrorMessage = "Ingrese el Monto de la Amortización")] public decimal? SsAmortizacion { get; set; }

    [JsonPropertyName("SsSaldoCapital")] public decimal? SsSaldoCapital { get; set; }

    [JsonPropertyName("SsInteres")] public decimal? SsInteres { get; set; }
    [JsonPropertyName("SsMora")] public decimal? SsMora { get; set; }

    [JsonPropertyName("FeVencimiento")] public string? FeVencimiento { get; set; }
    [JsonPropertyName("TxDescripcion")] public string? TxDescripcion { get; set; }

    [JsonPropertyName("CoEtapa")] public int? CoEtapa { get; set; }
    [JsonPropertyName("FlPagado")] public int? FlPagado { get; set; }

}

/*Reporte*/
public partial class CuotaModel : BaseModel
{

    //private void ddd()
    //{
    //    decimal frac = ((SsAmortizacion ?? 0) + (SsInteres ?? 0) + (SsMora ?? 0)) % 1;
    //    if (frac is > 0 and < (decimal)0.2)
    //    {
    //        frac = (decimal)0.2;
    //    }
    //    else if (frac is > (decimal)0.2 and < (decimal)0.2)
    //    {
    //        frac = (decimal)0.2;
    //    }
    //}


    [JsonPropertyName("SsCuotaDebe")] public decimal? SsCuotaDebe { get; set; }

    [JsonPropertyName("SsCuota")]
    public decimal? SsCuota
    {
        //Console.WriteLine(decimal.Round(numD, 1, MidpointRounding.AwayFromZero));
        get
        {
            if (SsAmortizacion == null && SsInteres == null && SsMora == null)
            {
                return null;
            }
            else
            {
                return (SsAmortizacion ?? 0) + (SsInteres ?? 0) + (SsMora ?? 0);
            }

        }
    }

    [JsonPropertyName("NoTipoCuota")] public string? NoTipoCuota { get; set; }
    [JsonPropertyName("NuOrdenTipoCuota")] public int? NuOrdenTipoCuota { get; set; }

    [JsonPropertyName("NoTipoCuotaProcesoNuPeriodo")]
    public string? NoTipoCuotaProcesoNuPeriodo
    {
        get
        {
            if (NoTipoCuota.NoNulo())
            {
                if (CoTipoCuota == EnuTipoGeneral.Urbano.TipoCuota.Cuota)
                {
                    return (CoCuotaProceso != null ? "C" + CuotaProceso.NuOrden + " " : null) + NoTipoCuota + " " + NuPeriodo;
                }
                else
                {
                    return (CoCuotaProceso != null ? "C" + CuotaProceso.NuOrden + " " : null) + NoTipoCuota;
                }
            }
            else
            {
                return null;
            }
        }
    }

    [JsonPropertyName("NoTipoCuotaNuPeriodo")]
    public string? NoTipoCuotaNuPeriodo
    {
        get
        {
            if (NoTipoCuota.NoNulo())
            {
                if (CoTipoCuota == EnuTipoGeneral.Urbano.TipoCuota.Cuota)
                {
                    return NoTipoCuota + " " + NuPeriodo;
                }
                else
                {
                    return NoTipoCuota;
                }
            }
            else
            {
                return null;
            }
        }
    }

    [JsonPropertyName("CuotaProceso")] public CuotaProcesoModel? CuotaProceso { get; set; }
    [JsonPropertyName("DocPago")] public DocPagoModel? DocPago { get; set; }

    [JsonPropertyName("CuotaVenta")] public CuotaVentaModel? CuotaVenta { get; set; }
    [JsonPropertyName("Venta")] public VentaModel? Venta { get; set; }

    [JsonPropertyName("VentaLst")] public List<VentaModel>? VentaLst { get; set; }
    [JsonPropertyName("ComprobanteLst")] public List<VentaModel>? ComprobanteLst { get; set; }

    [JsonPropertyName("NotaCredito")] public VentaModel? NotaCredito { get; set; }

    [JsonPropertyName("Cliente")] public PersonaModel? Cliente { get; set; }
    [JsonPropertyName("CreditoResumen")] public CreditoResumenModel? CreditoResumen { get; set; }
    [JsonPropertyName("CuotaResumen")] public CuotaResumenModel? CuotaResumen { get; set; }
    [JsonPropertyName("VentaReemplazo")] public VentaModel? VentaReemplazo { get; set; }

    //


    [JsonPropertyName("Lote")] public LoteModel? Lote { get; set; }

    [JsonPropertyName("CoCuotaEditableActual")] public int? CoCuotaEditableActual { get; set; }
    //[JsonPropertyName("CoCreditoRef")] public int? CoCreditoRef { get; set; }


    [JsonPropertyName("CoCuotaEditableSiguiente")] public int? CoCuotaEditableSiguiente { get; set; }


    [JsonPropertyName("Filter")] public FilterModel? Filter { get; set; }


}


//public partial class FilterModel
//{
//    /*Campo de busqueda*/
//    #region Property Query Search Fields
//    [JsonPropertyName("CoEtapa")] public int? CoEtapa { get; set; }
//    [JsonPropertyName("FeInicio")] public string FeInicio { get; set; }
//    [JsonPropertyName("FeFinal")] public string FeFinal { get; set; }
//    [JsonPropertyName("FlVencio")] public int? FlVencio { get; set; }

//    [JsonPropertyName("NoManzana")] public string NoManzana { get; set; }
//    [JsonPropertyName("CoModoPago")] public int? CoModoPago { get; set; }
//    [JsonPropertyName("FlBono")] public int? FlBono { get; set; }

//    [JsonPropertyName("NoInputSearch")] public string NoInputSearch { get; set; }

//    #endregion Property  Query Search Fields
//}