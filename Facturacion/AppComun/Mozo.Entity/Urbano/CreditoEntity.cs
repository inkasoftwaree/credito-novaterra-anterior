using Mozo.Entity.Maestro;

///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	16/11/2021	Created
///</history>
namespace Mozo.Entity.Urbano;
public partial class CreditoRcEntity : BaseEntity
{
    public int? CoEtapa { get; set; }
    public int? QtPeriodo { get; set; }
    public string FeCredito { get; set; }
    public decimal? SsTotalFinanciadoInicio { get; set; }
    public string NoModoPago { get; set; }


    public decimal? SsCostoTotal { get; set; }
    public decimal? SsSeparacion { get; set; }
    public decimal? SsInicial { get; set; }
    public decimal? SsDescuento { get; set; }
    public decimal? SsFinanciado { get; set; }


}
public partial class CreditoEntity : BaseEntity
{
    public int? CoProyecto { get; set; }
    public int? CoCredito { get; set; }
    public int? CoCliente { get; set; }
    public int? CoEtapa { get; set; }
    public int? CoLote { get; set; }
    public int? QtPeriodo { get; set; }
    public decimal? SsSeparacion { get; set; }
    public decimal? SsInicial { get; set; }
    public decimal? SsFinanciado { get; set; }
    public decimal? PqInteresAnual { get; set; }
    public decimal? PqInteresMensual { get; set; }
    public decimal? SsInteres { get; set; }
    public int? CoDocPagoInicial { get; set; }
    public int? CoDocPagoSeparacion { get; set; }
    public decimal? SsCostoTotal { get; set; }
    public decimal? SsDescuento { get; set; }

    //public decimal? SsBono { get; set; }
    public int? CoDocBono { get; set; }
    public int? CoBono { get; set; }

    public decimal? SsTotalFinanciadoInicio { get; set; }
    public decimal? SsCuota { get; set; }
    public string FeCredito { get; set; }
    public string FePrimeraCuota { get; set; }
    public int? CoVendedor { get; set; }
    public int? CoModoPago { get; set; }
}

public partial class CreditoEntity
{
    public BonoEntity Bono { get; set; }
    public DocPagoEntity DocBono { get; set; }
    public DocPagoEntity DocSeparacion { get; set; }
    public DocPagoEntity DocInicial { get; set; }
    public PersonaEntity Cliente { get; set; }
    public LoteEntity Lote { get; set; }
    public CreditoResumenEntity CreditoResumen { get; set; }
    public PersonaEntity Vendedor { get; set; }



    //public CuotaResumenEntity CuotaResumen { get; set; }
    //public CuotaEntity Cuota { get; set; }
    //public CuotaDetalleEntity CuotaDetalle { get; set; }
    //public DocPagoEntity DocCuotaDetalle { get; set; }


    #region Property Query Fields Join

    public string NoModoPago { get; set; }

    #endregion 


    #region Property Query Search Fields

    public int? FlBono { get; set; }
    public int? FlVencio { get; set; }
    public string NoManzana { get; set; }

    #endregion 


}