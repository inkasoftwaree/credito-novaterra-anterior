using System.Text.Json.Serialization;

using static Mozo.Comun.Helper.Global.Glo;

///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	16/11/2018	Created
///</history>
namespace Mozo.Model.Gasto;

[Serializable]
public class PlantillaModel : BaseModel
{
    [BasicAttr]
    [JsonPropertyName("CoPlantilla")]
    public int? CoPlantilla { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoCuenta")]
    public int? CoCuenta { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoTipoMovimiento")]
    public int? CoTipoMovimiento { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoCategoria")]
    public int? CoCategoria { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoSubCategoria")]
    public int? CoSubCategoria { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoBeneficiario")]
    public int? CoBeneficiario { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoCategoriaSubCategoria")]
    public string CoCategoriaSubCategoria { get; set; }
    //FeIngresoIni FeIngresoFin

    [JsonPropertyName("SsMonto")] public decimal SsMonto { get; set; }
    [JsonPropertyName("FeMovimiento")] public string FeMovimiento { get; set; }
    [JsonPropertyName("NoPlantilla")] public string NoPlantilla { get; set; }
    [JsonPropertyName("NoCategoria")] public string NoCategoria { get; set; }
    [JsonPropertyName("NoCuenta")] public string NoCuenta { get; set; }

    [JsonPropertyName("NoSubCategoria")] public string NoSubCategoria { get; set; }

    [JsonPropertyName("HoMovimiento")] public string HoMovimiento { get; set; }

    [JsonPropertyName("NoUsuarioBeneficiario")]
    public string NoUsuarioBeneficiario { get; set; }

    [JsonPropertyName("NoUsuarioProveedor")]
    public string NoUsuarioProveedor { get; set; }

    [JsonPropertyName("HoDevolucion")] public string HoDevolucion { get; set; }
    [JsonPropertyName("FlPrestamo")] public int? FlPrestamo { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoProveedor")]
    public int? CoProveedor { get; set; }

    [JsonPropertyName("FeDevolucion")] public string FeDevolucion { get; set; }
}