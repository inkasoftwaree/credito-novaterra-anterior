using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	16/11/2021	Created
///</history>
namespace Mozo.Model.Urbano;

[Serializable]
public partial class ComisionModel : BaseModel
{


    [JsonPropertyName("CoCredito")][Required(ErrorMessage = "Credito Requerido")] public int? CoCredito { get; set; }

    [JsonPropertyName("CoComision")] public int? CoComision { get; set; }

    [JsonPropertyName("FePago")] public string? FePago { get; set; }

    [JsonPropertyName("SsMonto")][Required(ErrorMessage = "Ingrese el monto")] public decimal? SsMonto { get; set; }

    [JsonPropertyName("TxDescripcion")] public string? TxDescripcion { get; set; }

    [JsonPropertyName("FlPagado")] public int? FlPagado { get; set; }
    [JsonPropertyName("CoEstadoBono")] public int? CoEstadoBono { get; set; }


}

public partial class ComisionModel : BaseModel
{
    [JsonPropertyName("NoPagado")]
    public string? NoPagado
    {
        get
        {

            if (FlPagado == 1)
            {
                return "Cancelado";
            }
            else
            {
                return "";
            }
        }
    }

    public bool CoEstReg2 { get; set; }
    [JsonPropertyName("NoEstadoBono")] public string? NoEstadoBono { get; set; }
    [JsonPropertyName("NoEstadoBonoColor")] public string? NoEstadoBonoColor { get; set; }
    [JsonPropertyName("SsMonto")] public decimal? PqComision { get; set; }

    [JsonPropertyName("FlPagaEstadoBono2")] public int? FlPagaEstadoBono2 { get; set; }
    [JsonPropertyName("FlPagaEstadoBono3")] public int? FlPagaEstadoBono3 { get; set; }

}