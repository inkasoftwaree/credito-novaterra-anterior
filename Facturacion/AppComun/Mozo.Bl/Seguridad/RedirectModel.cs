using System.Text.Json.Serialization;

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
public class RedirectModel : BaseModel
{
    //        @CoEmpresa INT,
    //@CoRedirect        INT,
    //	@CoPermiso INT,
    //    @CoPersona        INT,
    //	@CoModulo INT,
    //    @FeRedirect char (14)

    [JsonPropertyName("CoRedirect")] public int? CoRedirect { get; set; }
    [JsonPropertyName("CoPermiso")] public int? CoPermiso { get; set; }
    [JsonPropertyName("CoPersona")] public int? CoPersona { get; set; }
    [JsonPropertyName("CoModulo")] public int? CoModulo { get; set; }
    [JsonPropertyName("FeRedirect")] public string FeRedirect { get; set; }

    [JsonPropertyName("NoUsuario")] public string NoUsuario { get; set; }
    [JsonPropertyName("NoClave")] public string NoClave { get; set; }
}