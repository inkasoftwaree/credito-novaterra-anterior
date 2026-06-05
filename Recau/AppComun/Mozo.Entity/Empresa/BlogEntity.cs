namespace Mozo.Entity.Empresa;

public partial class BlogEntity : BaseEntity
{
    public int? CoBlog { get; set; }

    public int? CoAutor { get; set; }
    public string NoServicio { get; set; }
    public string NoSubServicio { get; set; }
    public int? CoServicio { get; set; }
    public int? CoSubServicio { get; set; }
    public string NoTitulo { get; set; }
    public string FeBlog { get; set; }
    public string TxBlog { get; set; }
    public string NoIdeaCentral { get; set; }
    public string NoAutor { get; set; }
    public string NoPersona { get; set; }
    public string NoApellidoP { get; set; }
    public string NoApellidoM { get; set; }

    //public ArchivoEntity Archivo { get; set; }
}

public partial class BlogEntity
{
    public int? QtMensaje { get; set; }
    public int? QtSubServicio { get; set; }
    public int? QtServicio { get; set; }
    public int? QtTop { get; set; }
}