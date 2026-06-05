using System.Text.Json.Serialization;

using Mozo.Model.Empresa;

using static Mozo.Comun.Helper.Global.Glo;

///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	16/11/2018	Created
///</history>
namespace Mozo.Model.Seguridad;

[Serializable]
public partial class EmpresaModel : BaseModel
{
    [JsonPropertyName("NoVision")] public string NoVision { get; set; }
    [JsonPropertyName("NoMision")] public string NoMision { get; set; }
    [JsonPropertyName("TxQuienSoy")] public string TxQuienSoy { get; set; }
    [JsonPropertyName("EmpresaModuloCol")] public List<EmpresaModuloModel> EmpresaModuloCol { get; set; }
    [JsonPropertyName("HorarioCol")] public IEnumerable<HorarioModel> HorarioCol { get; set; }
    [BasicAttr][JsonPropertyName("CoTabEmpresa")] public int? CoTabEmpresa { get; set; }
    [JsonPropertyName("NoDireccion")] public string NoDireccion { get; set; }
    [JsonPropertyName("NuDocumento")] public string NuDocumento { get; set; }
    [JsonPropertyName("NoLogoLigthExtension")] public string NoLogoLigthExtension { get; set; }
    [JsonPropertyName("NoLogoLigthArchivo")] public string NoLogoLigthArchivo { get; set; }

}

public partial class EmpresaModel
{




    [JsonPropertyName("SocialLst")] public List<SocialModel> SocialLst { get; set; }
    [JsonPropertyName("ImagenPageWebLst")] public List<ImagenWebModel> ImagenPageWebLst { get; set; }

    public string NoDireccionCompleto => string.Concat(NoDireccion,
        NoDistrito.NoNulo()
            ? string.Concat(", distrito de ", NoDistrito.PriLetraMayuscula(), ", provincia de ",
                NoProvincia.PriLetraMayuscula(), ", departamento de ", NoDepartamento.PriLetraMayuscula())
            : "");


}
