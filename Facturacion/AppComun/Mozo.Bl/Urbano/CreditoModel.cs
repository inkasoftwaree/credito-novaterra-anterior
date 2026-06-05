using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

using Mozo.Model.Maestro;
using Mozo.Model.Rrhh;

using static Mozo.Comun.Helper.Global.Glo;

///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	16/11/2021	Created
///</history>
namespace Mozo.Model.Urbano
{

    [Serializable]
    public partial class CreditoModel : BaseModel
    {
        [BasicAttr][JsonPropertyName("CoProyecto")][Required(ErrorMessage = "Seleccione el Proyecto")] public int? CoProyecto { get; set; }
        [BasicAttr][JsonPropertyName("CoCredito")] public int? CoCredito { get; set; }
        [BasicAttr][JsonPropertyName("CoCliente")][Required(ErrorMessage = "Seleccione el Cliente")] public int? CoCliente { get; set; }
        [BasicAttr][JsonPropertyName("CoEtapa")][Required(ErrorMessage = "Seleccione la Etapa")] public int? CoEtapa { get; set; }
        [BasicAttr][JsonPropertyName("CoLote")][Required(ErrorMessage = "Seleccione el Lote")] public int? CoLote { get; set; }
        [JsonPropertyName("FeCredito")][Required(ErrorMessage = "Ingrese la Fecha del Credito")] public string? FeCredito { get; set; }
        [BasicAttr][JsonPropertyName("CoModoPago")][Required(ErrorMessage = "Seleccione el Modo de Pago")] public int? CoModoPago { get; set; }


        [JsonPropertyName("CoModoPago")] public int? CoEstadoBono { get; set; }

        [JsonPropertyName("SsCostoTotal")][Required(ErrorMessage = "Ingrese el Costo Total")][Range(1, double.MaxValue, ErrorMessage = "El Costo Total debe ser mayor a 1")] public decimal? SsCostoTotal { get; set; }


        [JsonPropertyName("SsDescuento")] public decimal? SsDescuento { get; set; }

        [JsonPropertyName("CoBono")] public int? CoBono { get; set; }
        [JsonPropertyName("CoVendedor")] public int? CoVendedor { get; set; }
        [JsonPropertyName("CoCreditoRef")] public int? CoCreditoRef { get; set; }
        [JsonPropertyName("CoContrato")] public int? CoContrato { get; set; }



        [JsonPropertyName("FlContratoSeparacion")] public int? FlContratoSeparacion { get; set; }
        [JsonPropertyName("FlContratoNovaterra")] public int? FlContratoNovaterra { get; set; }
        [JsonPropertyName("FlFormularioSTP")] public int? FlFormularioSTP { get; set; }
        [JsonPropertyName("FlCronograma")] public int? FlCronograma { get; set; }
        [JsonPropertyName("FlVoucherPago")] public int? FlVoucherPago { get; set; }
        [JsonPropertyName("FlDniPropietario")] public int? FlDniPropietario { get; set; }
        [JsonPropertyName("FlDniCargaFamiliar")] public int? FlDniCargaFamiliar { get; set; }
        [JsonPropertyName("FlEntregado")] public int? FlEntregado { get; set; }




    }

    public partial class CreditoModel
    {


        [JsonPropertyName("CoMotivoAnulacion")] public int? CoMotivoAnulacion { get; set; }
        [JsonPropertyName("CoCuotaProceso")] public int? CoCuotaProceso { get; set; }
        [JsonPropertyName("Lote")] public LoteModel? Lote { get; set; }

        [JsonPropertyName("Bono")] public BonoModel? Bono { get; set; }

        [JsonPropertyName("Contrato")] public ContratoModel? Contrato { get; set; }

        [JsonPropertyName("CuotaLst")] public List<CuotaModel>? CuotaLst { get; set; }

        [JsonPropertyName("CuotaProcesoLst")] public List<CuotaProcesoModel>? CuotaProcesoLst { get; set; }
        [JsonPropertyName("CuotaProceso")] public CuotaProcesoModel? CuotaProceso { get; set; }
        [JsonPropertyName("Cliente")] public PersonaModel? Cliente { get; set; }
        [JsonPropertyName("Vendedor")] public PersonaModel? Vendedor { get; set; }
        [JsonPropertyName("CreditoResumen")] public CreditoResumenModel? CreditoResumen { get; set; }

        [JsonPropertyName("ResumenCuotaProceso")] public ResumenCuotaProcesoModel? ResumenCuotaProceso { get; set; }



        [JsonPropertyName("SsFinanciamento")]
        public decimal? SsFinanciamento
        {
            get
            {

                return (SsCostoTotal ?? 0) - (SsDescuento ?? 0);
            }
        }

        [JsonPropertyName("SsAmorizacionDeuda")]
        public decimal? SsAmorizacionDeuda
        {
            get
            {

                return (SsFinanciamento ?? 0) - (CreditoResumen?.SsAmortizacionPagoCredito ?? 0);
            }
        }
        //LblResumen_TotalDeuda.Text = (Model.SsFinanciamento - Model.CreditoResumen.SsAmortizacionPagoCredito).NumFormatExcel(2);


        #region Property Query Fields Join

        [JsonPropertyName("NoModoPago")] public string? NoModoPago { get; set; }

        [JsonPropertyName("SsTotalPago")] public decimal? SsTotalPago { get; set; }

        #endregion

        [JsonPropertyName("NoEstadoBono")] public string? NoEstadoBono { get; set; }

        [JsonPropertyName("NoEstadoBonoColor")] public string? NoEstadoBonoColor { get; set; }

        #region Property Fields Title
        [JsonPropertyName("NoProyecto")] public string? NoProyecto { get; set; }
        [JsonPropertyName("NoEtapa")] public string? NoEtapa { get; set; }

        #endregion

        [JsonPropertyName("SsComision")] public decimal? SsComision { get; set; }

        [JsonPropertyName("Comision")] public ComisionModel? Comision { get; set; }




        [JsonPropertyName("Venta")] public VentaModel? Venta { get; set; }
        [JsonPropertyName("DocPago")] public DocPagoModel? DocPago { get; set; }

    }
}