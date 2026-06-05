namespace Mozo.Entity.Seguridad;

public partial class PermisoEntity : BaseEntity
{
    public int? CoPermiso { get; set; }
    public int? CoPersona { get; set; }
    public string NoUsuario { get; set; }
    public string NoClave { get; set; }
    public string CoLang { get; set; }


}

public partial class PermisoEntity
{
    //  public int? CoIngreso { get; set; }


    // public int? CoTabPermiso { get; set; }


    //  public int? CoLocal { get; set; }


    //public string FeExpiracion { get; set; }

    public string FeExpiracion { get; set; }
    public string NuDocumento { get; set; }
    public ModuloUsuarioEntity ModuloUsuario { get; set; }

    public FilterEntity Filter { get; set; }



    //  [JsonPropertyName("ModuloUsuarioCol")] public List<ModuloUsuarioModel> ModuloUsuarioCol { get; set; }






    //[JsonPropertyName("NoClaveNuevo")] public string NoClaveNuevo { get; set; }
    //[JsonPropertyName("NoCorreo")] public string NoCorreo { get; set; }

    //[JsonPropertyName("NoCelular")] public string NoCelular { get; set; }
    //[JsonPropertyName("NoTelefono")] public string NoTelefono { get; set; }
    //[BasicAttr][JsonPropertyName("CoTipoDocumento")] public int? CoTipoDocumento { get; set; }
    //[JsonPropertyName("NuDocumento")] public string NuDocumento { get; set; }
    //[JsonPropertyName("NoPersona")] public string NoPersona { get; set; }
    //[JsonPropertyName("NoApellidoP")] public string NoApellidoP { get; set; }
    //[JsonPropertyName("NoApellidoM")] public string NoApellidoM { get; set; }

    //[JsonPropertyName("FeNacimiento")] public string FeNacimiento { get; set; }
    //[JsonPropertyName("NoWeb")] public string NoWeb { get; set; }
    //[JsonPropertyName("NoDireccion")] public string NoDireccion { get; set; }
    //[JsonPropertyName("NoCodigoPostal")] public string NoCodigoPostal { get; set; }

    //[JsonPropertyName("FeAlta")] public string FeAlta { get; set; }
    //[JsonPropertyName("NoNombreCompleto")]  public string NoNombreCompleto
    //{
    //    get
    //    {
    //        if (NoPersona != null)
    //            return string.Concat(NoPersona, " ", NoApellidoP, " ", NoApellidoM);
    //        return null;
    //    }
    //}
}