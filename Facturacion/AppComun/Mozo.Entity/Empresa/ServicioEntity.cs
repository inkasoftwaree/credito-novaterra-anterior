namespace Mozo.Entity.Empresa;

public partial class ServicioEntity : BaseEntity
{
    public int? CoServicio { get; set; }
    public int? CoTipo { get; set; }
    public int? CoSubTipo { get; set; }
    public int? FlMuestraImagen { get; set; }
    public string TxDescripcion { get; set; }
    public string TxDescripcionCorta { get; set; }

    public string NoTitulo { get; set; }
    //public ArchivoEntity Archivo { get; set; }
}

public partial class ServicioEntity
{
    public int? NuOrden { get; set; }
    public int? NuSubOrden { get; set; }

    public string NoDescripcionTipo { get; set; }
    public string NoDescripcionSubTipo { get; set; }


    public string NoTipo { get; set; }
    public string NoSubTipo { get; set; }

}