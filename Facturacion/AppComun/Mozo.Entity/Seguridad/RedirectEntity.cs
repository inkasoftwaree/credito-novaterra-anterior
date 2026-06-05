namespace Mozo.Entity.Seguridad;

public class RedirectEntity : BaseEntity
{
    public int? CoRedirect { get; set; }
    public int? CoPermiso { get; set; }
    public int? CoPersona { get; set; }
    public int? CoModulo { get; set; }
    public string FeRedirect { get; set; }

    public string NoUsuario { get; set; }
    public string NoClave { get; set; }
}