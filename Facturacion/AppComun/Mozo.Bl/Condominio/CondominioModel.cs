using System.Text.Json.Serialization;

using static Mozo.Comun.Helper.Global.Glo;

///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	10-04-2020	Created
///</history>
namespace Mozo.Model.Condominio;

[Serializable]
public class CondominioModel : BaseModel
{
    [BasicAttr]
    [JsonPropertyName("CoCondominio")]
    public int? CoCondominio { get; set; }

    [JsonPropertyName("NoCondominio")] public string NoCondominio { get; set; }


    [JsonPropertyName("NoDireccion")] public string NoDireccion { get; set; }

    //[BasicAttr()] [JsonPropertyName("CoUbigeo")] public string CoUbigeo { get; set; }
    //[JsonPropertyName("CoDepartamento")] public string CoDepartamento { get; set; }
    //[JsonPropertyName("CoProvincia")] public string CoProvincia { get; set; }
    //[JsonPropertyName("CoDistrito")] public string CoDistrito { get; set; }
    //[JsonPropertyName("NoDepartamento")] public string NoDepartamento { get; set; }
    //[JsonPropertyName("NoProvincia")] public string NoProvincia { get; set; }
    //[JsonPropertyName("NoDistrito")] public string NoDistrito { get; set; }
    [BasicAttr]
    [JsonPropertyName("CoTipoPredio")]
    public int? CoTipoPredio { get; set; }


    [JsonPropertyName("EdificioCol")] public List<EdificioModel> EdificioCol { get; set; }
}