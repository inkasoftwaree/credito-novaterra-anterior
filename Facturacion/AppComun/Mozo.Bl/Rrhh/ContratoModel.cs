using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	16/05/2023	Created
///</history>
namespace Mozo.Model.Rrhh;
[Serializable]
public partial class ContratoModel : BaseModel
{
    [JsonPropertyName("CoContrato")] public int? CoContrato { get; set; }
    [JsonPropertyName("CoPersona")][Required(ErrorMessage = "Ingrese la persona")] public int? CoPersona { get; set; }
    [JsonPropertyName("CoPerfil")][Required(ErrorMessage = "Ingrese el perfil")] public int? CoPerfil { get; set; }
    [JsonPropertyName("FeContrato")][Required(ErrorMessage = "Ingrese la fecha del contrato")] public string? FeContrato { get; set; }

    [JsonPropertyName("SsMontoBruto")][Required(ErrorMessage = "Ingrese el monto bruto")] public decimal? SsMontoBruto { get; set; }

    [JsonPropertyName("TxDescripcion")] public string? TxDescripcion { get; set; }

    [JsonPropertyName("FeInicio")] public string? FeInicio { get; set; }

    [JsonPropertyName("FeFinal")] public string? FeFinal { get; set; }

    [JsonPropertyName("FlComisionistaVenta")][Required(ErrorMessage = "haga check en comisionista")] public int? FlComisionistaVenta { get; set; }
    [JsonPropertyName("SsMonto1")] public decimal? SsMonto1 { get; set; }
    [JsonPropertyName("SsMonto2")] public decimal? SsMonto2 { get; set; }

}

public partial class ContratoModel : BaseModel
{
    [JsonPropertyName("NoPerfil")] public string? NoPerfil { get; set; }

    [JsonPropertyName("SsComision")] public decimal? SsComision { get; set; }
}