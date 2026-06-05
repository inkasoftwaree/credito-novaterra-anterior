namespace Mozo.Entity.Condominio;

public class PeriodoEntity : BaseEntity
{
    public int? CoPeriodo { get; set; }
    public int? CoCondominio { get; set; }
    public string NoCondominio { get; set; }
    public int? CoPredio { get; set; }
    public int? QtPredio { get; set; }


    public int? CoEdificio { get; set; }
    public int? CoTipoServicio { get; set; }

    public int? NuOrden { get; set; }
    public int? NuAnno { get; set; }


    public string FeInicial { get; set; }
    public string FeFinal { get; set; }

    public string NoEdificio { get; set; }

    //public List<ConsumoEntity> ConsumoCol { get; set; }

    //  public List<PredioEntity> PredioCol { get; set; }

    public int? QtConsumo { get; set; }
}