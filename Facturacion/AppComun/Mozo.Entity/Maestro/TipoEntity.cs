namespace Mozo.Entity.Maestro;

public partial class TipoEntity : BaseEntity
{
    public int? CoGrupo { get; set; }
    public int? CoModulo { get; set; }
    public int? CoTipo { get; set; }
    public int? NuOrden { get; set; }
    public string NoTipo { get; set; }
    public string NoSigla { get; set; }
    public int? CoGrupoPadre { get; set; }
    public int? CoTipoPadre { get; set; }
    public int? FlDefault { get; set; }
    public int? FlGeneral { get; set; }
    public string TxDescripcion { get; set; }
    public string NoIcono { get; set; }
    public string NoColor { get; set; }
    public string NoValor { get; set; }
    public string NoComando { get; set; }

}
public partial class TipoEntity
{
    public string NoModulo { get; set; }
    public string NoModuloDescripcion { get; set; }

    public string NoGrupoPadre { get; set; }
    public string NoTipoPadre { get; set; }
    public string NoGrupo { get; set; }

    public int? QtHijo { get; set; }

    public FilterEntity Filter { get; set; }
    //public string NoArchivoFormato { get; set; }
    /*Sub TIpo*/
    public int? CoSubGrupo { get; set; }
    public int? CoSubTipo { get; set; }
    public int? NuSubOrden { get; set; }
    public string NoSubTipo { get; set; }
    public int? FlSubGeneral { get; set; }
    public string NoSubValor { get; set; }
    public string NoSubSigla { get; set; }
}