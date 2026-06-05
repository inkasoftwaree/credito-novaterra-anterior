using Mozo.Model.Maestro;
using System.Text.Json.Serialization;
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
    [BasicAttr][JsonPropertyName("CoProyecto")] public int? CoProyecto { get; set; }
    [BasicAttr][JsonPropertyName("CoCredito")] public int? CoCredito { get; set; }

    [BasicAttr][JsonPropertyName("CoCuota")] public int? CoCuota { get; set; }
    [BasicAttr][JsonPropertyName("CoCuotaAnterior")] public int? CoCuotaAnterior { get; set; }

    [BasicAttr][JsonPropertyName("NuPeriodo")] public int? NuPeriodo { get; set; }

    [JsonPropertyName("SsSaldoCapital")] public decimal? SsSaldoCapital { get; set; }
    [JsonPropertyName("SsAmortizacion")] public decimal? SsAmortizacion { get; set; }
    [JsonPropertyName("SsInteres")] public decimal? SsInteres { get; set; }
    [JsonPropertyName("SsCuota")] public decimal? SsCuota { get; set; }
    [JsonPropertyName("SsComision")] public decimal? SsComision { get; set; }
    [JsonPropertyName("SsCuotaTotal")] public decimal? SsCuotaTotal { get; set; }
    [JsonPropertyName("SsAbono")] public decimal? SsAbono { get; set; }
    [JsonPropertyName("FeVencimiento")] public string? FeVencimiento { get; set; }
    [JsonPropertyName("TxDescripcion")] public string? TxDescripcion { get; set; }
    [JsonPropertyName("SsCuotaPago")] public decimal? SsCuotaPago { get; set; }

    [JsonPropertyName("CoEtapa")] public int? CoEtapa { get; set; } /*Campo que falta añadir - error de diseño*/
}

/*Reporte*/
public partial class CuotaModel : BaseModel
{
    [JsonPropertyName("Cliente")] public PersonaModel Cliente { get; set; }
    [JsonPropertyName("CreditoResumen")] public CreditoResumenModel CreditoResumen { get; set; }
    [JsonPropertyName("CuotaResumen")] public CuotaResumenModel CuotaResumen { get; set; }

    [JsonPropertyName("Lote")] public LoteModel Lote { get; set; }


    [JsonPropertyName("DocCuotaDetalle")] public DocPagoModel DocCuotaDetalle { get; set; }
    [JsonPropertyName("CuotaDetalle")] public CuotaDetalleModel CuotaDetalle { get; set; }
    [JsonPropertyName("CuotaDetalleLst")] public List<CuotaDetalleModel> CuotaDetalleLst { get; set; }



    [JsonPropertyName("Filter")] public FilterModel Filter { get; set; }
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