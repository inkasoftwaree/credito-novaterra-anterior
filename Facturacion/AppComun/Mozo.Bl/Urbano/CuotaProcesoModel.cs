using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Mozo.Model.Urbano
{
    [Serializable()]
    public partial class CuotaProcesoModel : BaseModel
    {
        [JsonPropertyName("CoCredito")][Required(ErrorMessage = "Ingrese Credito de Cuota Proceso")] public int? CoCredito { get; set; }
        [JsonPropertyName("CoCuotaProceso")] public int? CoCuotaProceso { get; set; }
        [JsonPropertyName("NuOrden")] public int? NuOrden { get; set; }
        [JsonPropertyName("SsFinanciamiento")][Required(ErrorMessage = "Ingrese el Financiamiento")] public decimal? SsFinanciamiento { get; set; }
        //[JsonPropertyName("SsDescuento")] public decimal? SsDescuento { get; set; }

        [JsonPropertyName("FePrimeraCuota")] public string? FePrimeraCuota { get; set; }
        [JsonPropertyName("QtPeriodo")][Required(ErrorMessage = "Ingrese el número de Periodos")][Range(double.MinValue, double.MaxValue, ErrorMessage = "En Peridos ingrese Numero Mayor o igual a Cero")] public int? QtPeriodo { get; set; }
        [JsonPropertyName("PqInteresAnual")] public decimal? PqInteresAnual { get; set; }
        [JsonPropertyName("PqInteresMensual")] public decimal? PqInteresMensual { get; set; }
        [JsonPropertyName("SsMontoCuota")] public decimal? SsMontoCuota { get; set; }

        [JsonPropertyName("PqITF")] public decimal? PqITF { get; set; }
        //decimal.Round(((SsAmortizacion ?? 0) + (SsInteres ?? 0) + (SsMora ?? 0)),1, MidpointRounding.AwayFromZero);
    }
    public partial class CuotaProcesoModel
    {
        //[JsonPropertyName("SsMontoCuotaRedondeo")]
        //public decimal SsMontoCuotaRedondeo
        //{
        //    get
        //    {

        //        return decimal.Round(SsMontoCuota??0, 1, MidpointRounding.AwayFromZero);
        //    }
        //}
        [JsonPropertyName("ResumenCuotaProceso")] public ResumenCuotaProcesoModel? ResumenCuotaProceso { get; set; }
    }

    public partial class ResumenCuotaProcesoModel
    {


        [JsonPropertyName("QtInicial")] public int? QtInicial { get; set; }
        [JsonPropertyName("QtSeparacion")] public int? QtSeparacion { get; set; }
        [JsonPropertyName("CoCuotaProceso")] public int? QtCuota { get; set; }
        [JsonPropertyName("CoCuotaProceso")] public int? QtAbono { get; set; }
        [JsonPropertyName("QtCuotaAutomatico")] public int? QtCuotaAutomatico { get; set; }


        [JsonPropertyName("QtInicialPagado")] public int? QtInicialPagado { get; set; }
        [JsonPropertyName("QtSeparacionPagado")] public int? QtSeparacionPagado { get; set; }
        [JsonPropertyName("QtCuotaPagado")] public int? QtCuotaPagado { get; set; }
        [JsonPropertyName("QtAbonoPagado")] public int? QtAbonoPagado { get; set; }
        [JsonPropertyName("QtCuotaAutomaticoPagado")] public int? QtCuotaAutomaticoPagado { get; set; }
        [JsonPropertyName("QtCuotaAutomaticoPagadoMenorMonto")] public int? QtCuotaAutomaticoPagadoMenorMonto { get; set; }



        [JsonPropertyName("SsAmortizacionInicial")] public decimal? SsAmortizacionInicial { get; set; }
        [JsonPropertyName("SsAmortizacionSeparacion")] public decimal? SsAmortizacionSeparacion { get; set; }
        [JsonPropertyName("SsAmortizacionCuota")] public decimal? SsAmortizacionCuota { get; set; }
        [JsonPropertyName("SsAmortizacionAbono")] public decimal? SsAmortizacionAbono { get; set; }
        [JsonPropertyName("SsAmortizacionCuotaAutomatico")] public decimal? SsAmortizacionCuotaAutomatico { get; set; }

        [JsonPropertyName("SsInteresInicial")] public decimal? SsInteresInicial { get; set; }
        [JsonPropertyName("SsInteresSeparacion")] public decimal? SsInteresSeparacion { get; set; }
        [JsonPropertyName("SsInteresCuota")] public decimal? SsInteresCuota { get; set; }
        [JsonPropertyName("SsInteresAbono")] public decimal? SsInteresAbono { get; set; }
        [JsonPropertyName("SsInteresCuotaAutomatico")] public decimal? SsInteresCuotaAutomatico { get; set; }

        [JsonPropertyName("SsMoraInicial")] public decimal? SsMoraInicial { get; set; }
        [JsonPropertyName("SsMoraSeparacion")] public decimal? SsMoraSeparacion { get; set; }
        [JsonPropertyName("SsMoraCuota")] public decimal? SsMoraCuota { get; set; }
        [JsonPropertyName("SsMoraAbono")] public decimal? SsMoraAbono { get; set; }
        [JsonPropertyName("SsMoraCuotaAutomatico")] public decimal? SsMoraCuotaAutomatico { get; set; }

        [JsonPropertyName("SsAmortizacionInicialPagado")] public decimal? SsAmortizacionInicialPagado { get; set; }
        [JsonPropertyName("SsAmortizacionSeparacionPagado")] public decimal? SsAmortizacionSeparacionPagado { get; set; }
        [JsonPropertyName("SsAmortizacionCuotaPagado")] public decimal? SsAmortizacionCuotaPagado { get; set; }
        [JsonPropertyName("SsAmortizacionAbonoPagado")] public decimal? SsAmortizacionAbonoPagado { get; set; }
        [JsonPropertyName("SsAmortizacionCuotaAutomaticoPagado")] public decimal? SsAmortizacionCuotaAutomaticoPagado { get; set; }

        [JsonPropertyName("SsInteresInicialPagado")] public decimal? SsInteresInicialPagado { get; set; }
        [JsonPropertyName("SsInteresSeparacionPagado")] public decimal? SsInteresSeparacionPagado { get; set; }
        [JsonPropertyName("SsInteresCuotaPagado")] public decimal? SsInteresCuotaPagado { get; set; }
        [JsonPropertyName("SsInteresAbonoPagado")] public decimal? SsInteresAbonoPagado { get; set; }
        [JsonPropertyName("SsInteresCuotaAutomaticoPagado")] public decimal? SsInteresCuotaAutomaticoPagado { get; set; }

        [JsonPropertyName("SsMoraInicialPagado")] public decimal? SsMoraInicialPagado { get; set; }
        [JsonPropertyName("SsMoraSeparacionPagado")] public decimal? SsMoraSeparacionPagado { get; set; }
        [JsonPropertyName("SsMoraCuotaPagado")] public decimal? SsMoraCuotaPagado { get; set; }
        [JsonPropertyName("SsMoraAbonoPagado")] public decimal? SsMoraAbonoPagado { get; set; }
        [JsonPropertyName("SsMoraCuotaAutomaticoPagado")] public decimal? SsMoraCuotaAutomaticoPagado { get; set; }

        public decimal? QtTotal { get => (QtInicial ?? 0) + (QtSeparacion ?? 0) + (QtCuota ?? 0) + (QtAbono ?? 0) + (QtCuotaAutomatico ?? 0); }

        public decimal? QtTotalPagado { get => (QtInicialPagado ?? 0) + (QtSeparacionPagado ?? 0) + (QtCuotaPagado ?? 0) + (QtAbonoPagado ?? 0) + (QtCuotaAutomaticoPagado ?? 0); }

        public decimal? SsInicial { get => (SsAmortizacionInicial ?? 0) + (SsInteresInicial ?? 0) + (SsMoraInicial ?? 0); }
        public decimal? SsSeparacion { get => (SsAmortizacionSeparacion ?? 0) + (SsInteresSeparacion ?? 0) + (SsMoraSeparacion ?? 0); }
        public decimal? SsCuota { get => (SsAmortizacionCuota ?? 0) + (SsInteresCuota ?? 0) + (SsMoraCuota ?? 0); }
        public decimal? SsAbono { get => (SsAmortizacionAbono ?? 0) + (SsInteresAbono ?? 0) + (SsMoraAbono ?? 0); }
        public decimal? SsCuotaAutomatico { get => (SsAmortizacionCuotaAutomatico ?? 0) + (SsInteresCuotaAutomatico ?? 0) + (SsMoraCuotaAutomatico ?? 0); }

        public decimal? SsTotal { get => (SsInicial ?? 0) + (SsSeparacion ?? 0) + (SsCuota ?? 0) + (SsAbono ?? 0) + (SsCuotaAutomatico ?? 0); }


        public decimal? SsInicialPagado { get => (SsAmortizacionInicialPagado ?? 0) + (SsInteresInicialPagado ?? 0) + (SsMoraInicialPagado ?? 0); }
        public decimal? SsSeparacionPagado { get => (SsAmortizacionSeparacionPagado ?? 0) + (SsInteresSeparacionPagado ?? 0) + (SsMoraSeparacionPagado ?? 0); }
        public decimal? SsCuotaPagado { get => (SsAmortizacionCuotaPagado ?? 0) + (SsInteresCuotaPagado ?? 0) + (SsMoraCuotaPagado ?? 0); }
        public decimal? SsAbonoPagado { get => (SsAmortizacionAbonoPagado ?? 0) + (SsInteresAbonoPagado ?? 0) + (SsMoraAbonoPagado ?? 0); }
        public decimal? SsCuotaAutomaticoPagado { get => (SsAmortizacionCuotaAutomaticoPagado ?? 0) + (SsInteresCuotaAutomaticoPagado ?? 0) + (SsMoraCuotaAutomaticoPagado ?? 0); }



        public decimal? SsTotalPagado { get => (SsInicialPagado ?? 0) + (SsSeparacionPagado ?? 0) + (SsCuotaPagado ?? 0) + (SsAbonoPagado ?? 0) + (SsCuotaAutomaticoPagado ?? 0); }



    }



}