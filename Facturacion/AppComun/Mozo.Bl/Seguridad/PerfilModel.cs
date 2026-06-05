using System.Text.Json.Serialization;

using static Mozo.Comun.Helper.Global.Glo;

namespace Mozo.Model.Seguridad;

[Serializable]
public partial class PerfilModel : BaseModel
{
    [BasicAttr]
    [JsonPropertyName("CoPerfil")]
    public int? CoPerfil { get; set; }

    [JsonPropertyName("NoPerfil")] public string? NoPerfil { get; set; }



    [BasicAttr]
    [JsonPropertyName("CoModulo")]
    public int? CoModulo { get; set; }

    [JsonPropertyName("NoModuloDescripcion")]
    public string? NoModuloDescripcion { get; set; }

    [JsonPropertyName("FlDefault")] public int? FlDefault { get; set; }
}
public partial class PerfilModel
{
    [JsonPropertyName("PerfilPrivilegioCol")] public IEnumerable<PerfilPrivilegioModel>? PerfilPrivilegioCol { get; set; }
    public string? NoDefault
    {
        get
        {
            if (FlDefault == 1)
            {
                return "Default";
            }
            else
            {
                return null;
            }

        }
    }
}