using System.Text.Json.Serialization;

using static Mozo.Comun.Helper.Global.Glo;

namespace Mozo.Model.Seguridad;

[Serializable]
public partial class ModuloUsuarioModel : BaseModel
{
    public static readonly string ICON_DEFAULT_MODULO = "flaticon-layer";
    private string _NoIcono;

    [BasicAttr][JsonPropertyName("CoModuloUsuario")] public int? CoModuloUsuario { get; set; }
    [BasicAttr][JsonPropertyName("CoPerfil")] public int? CoPerfil { get; set; }
    [BasicAttr][JsonPropertyName("CoPersona")] public int? CoPersona { get; set; }
    [JsonPropertyName("FeExpiracion")] public string FeExpiracion { get; set; }
    [JsonPropertyName("NoPerfil")] public string NoPerfil { get; set; }
    [JsonPropertyName("NoArea")] public string NoArea { get; set; }
    [BasicAttr][JsonPropertyName("NuOrden")] public int? NuOrden { get; set; }
    [JsonPropertyName("TxConfiguracion")] public string TxConfiguracion { get; set; }
    [JsonPropertyName("NoCarpetaVirtual")] public string NoCarpetaVirtual { get; set; }
    [JsonPropertyName("MenuCol")] public List<MenuModel> MenuCol { get; set; }
    [BasicAttr][JsonPropertyName("CoGrupo")] public int? CoGrupo { get; set; }
    [JsonPropertyName("NoGrupo")] public string NoGrupo { get; set; }
    [JsonPropertyName("NoPersona")] public string NoPersona { get; set; }
    [JsonPropertyName("NoApellidoP")] public string NoApellidoP { get; set; }
    [JsonPropertyName("NoApellidoM")] public string NoApellidoM { get; set; }
    [JsonPropertyName("NoModuloDescripcion")] public string NoModuloDescripcion { get; set; }
    [BasicAttr][JsonPropertyName("CoModulo")] public int? CoModulo { get; set; }
    [JsonPropertyName("NoUrlWeb")] public string NoUrlWeb { get; set; }
    [JsonPropertyName("NoUrlWebApi")] public string NoUrlWebApi { get; set; }

    [JsonPropertyName("FlOnlyTypeMasterTable")]
    public int? FlOnlyTypeMasterTable { get; set; }


    [JsonPropertyName("NoNombreCompleto")]
    public string NoNombreCompleto
    {
        get
        {
            if (NoPersona != null)
                return string.Concat(NoPersona, " ", NoApellidoP, " ", NoApellidoM);
            return null;
        }
    }

    [JsonPropertyName("NoIcono")]
    public string NoIcono
    {
        get => _NoIcono == null ? ICON_DEFAULT_MODULO : _NoIcono;
        set => _NoIcono = value;
    }
}

public partial class ModuloUsuarioModel
{
    //[JsonPropertyName("IConfigModule")] public IConfigModule Config { get; set; }        
}