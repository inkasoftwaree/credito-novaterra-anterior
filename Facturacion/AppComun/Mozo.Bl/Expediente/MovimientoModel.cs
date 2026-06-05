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
namespace Mozo.Model.Expediente;

[Serializable]
public class MovimientoModel : BaseModel
{
    [BasicAttr]
    [JsonPropertyName("CoMovimiento")]
    public int? CoMovimiento { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoCuenta")]
    public int? CoCuenta { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoExpediente")]
    public int? CoExpediente { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoCategoria")]
    public int? CoCategoria { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoSubCategoria")]
    public int? CoSubCategoria { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoAreaAnterior")]
    public int? CoAreaAnterior { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoResponsableAnterior")]
    public int? CoResponsableAnterior { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoProveedor")]
    public int? CoProveedor { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoAreaActual")]
    public int? CoAreaActual { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoTipoMovimiento")]
    public int? CoTipoMovimiento { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoResponsableActual")]
    public int? CoResponsableActual { get; set; }

    [JsonPropertyName("FeMovimiento")] public string FeMovimiento { get; set; }
    [JsonPropertyName("TxDescripcion")] public string TxDescripcion { get; set; }
    [JsonPropertyName("SsMonto")] public double? SsMonto { get; set; }
    [JsonPropertyName("FlPrestamo")] public int? FlPrestamo { get; set; }
    [JsonPropertyName("FeDevolucion")] public string FeDevolucion { get; set; }
    [JsonPropertyName("FlTraspaso")] public int? FlTraspaso { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoBeneficiario")]
    public int? CoBeneficiario { get; set; }

    [JsonPropertyName("SsMontoDevolucion")]
    public double? SsMontoDevolucion { get; set; }
}