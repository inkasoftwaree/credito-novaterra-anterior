namespace Mozo.Entity.Condominio;

public class EdificioEntity : BaseEntity
{
    public int? CoEdificio { get; set; }
    public int? CoCondominio { get; set; }
    public string NoCondominio { get; set; }
    public string NoEdificio { get; set; }
    public string NuEdificio { get; set; }

    public int? CoTipoPredio { get; set; }

    //public IEnumerable<PeriodoEntity> PeriodoCol { get; set; }
    //public IEnumerable<ServicioEntity> ServicioCol { get; set; }
}