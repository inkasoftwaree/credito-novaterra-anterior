namespace Mozo.Entity.Condominio;

public class CondominioEntity : BaseEntity
{
    public int? CoCondominio { get; set; }
    public string NoCondominio { get; set; }

    public string NoDireccion { get; set; }

    //public string CoUbigeo { get; set; }
    //public string CoDepartamento { get; set; }
    //public string CoProvincia { get; set; }
    //public string CoDistrito { get; set; }
    //public string NoDepartamento { get; set; }
    //public string NoProvincia { get; set; }
    //public string NoDistrito { get; set; }
    public int? CoTipoPredio { get; set; }
}