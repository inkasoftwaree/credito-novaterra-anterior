using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

using static Mozo.Comun.Helper.Global.Glo;

namespace Mozo.Model.Seguridad;

[Serializable]
public partial class PermisoModel : BaseModel
{
    [BasicAttr][JsonPropertyName("CoPermiso")] public int? CoPermiso { get; set; }
    [BasicAttr][JsonPropertyName("CoPersona")] public int? CoPersona { get; set; }
    [JsonPropertyName("NoUsuario")][Required(ErrorMessage = "Ingrese el Usuario")] public string? NoUsuario { get; set; }
    [JsonPropertyName("NoClave")][Required(ErrorMessage = "Ingrese la Clave")] public string? NoClave { get; set; }
    [JsonPropertyName("CoLang")] public string? CoLang { get; set; }
}

public partial class PermisoModel
{

    [BasicAttr][JsonPropertyName("CoTabPermiso")] public int? CoTabPermiso { get; set; }
    [JsonPropertyName("CoModulo")] public int? CoModulo { get; set; }
    [BasicAttr][JsonPropertyName("CoLocal")] public int? CoLocal { get; set; }
    [JsonPropertyName("FeExpiracion")] public string? FeExpiracion { get; set; }

    [JsonPropertyName("NuDocumento")] public string? NuDocumento { get; set; }
    [JsonPropertyName("ModuloUsuario")] public ModuloUsuarioModel? ModuloUsuario { get; set; }
    [JsonPropertyName("ModuloUsuarioCol")] public List<ModuloUsuarioModel?>? ModuloUsuarioCol { get; set; }
    [JsonPropertyName("Filter")] public FilterModel? Filter { get; set; }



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