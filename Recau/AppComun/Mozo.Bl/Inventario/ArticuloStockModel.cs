using System.Text.Json.Serialization;
using static Mozo.Comun.Helper.Global.Glo;

///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	04/10/2021	Created
///</history>
namespace Mozo.Model.Inventario;

[Serializable]
public partial class ArticuloStockModel : BaseModel
{
    [BasicAttr]
    [JsonPropertyName("CoArticuloStock")]
    public int? CoArticuloStock { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoArticulo")]
    public int? CoArticulo { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoAlmacen")]
    public int? CoAlmacen { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoLocal")]
    public int? CoLocal { get; set; }

    [BasicAttr]
    [JsonPropertyName("QtInicial")]
    public int? QtInicial { get; set; }

    [BasicAttr]
    [JsonPropertyName("QtMaxima")]
    public int? QtMaxima { get; set; }

    [BasicAttr]
    [JsonPropertyName("QtMinima")]
    public int? QtMinima { get; set; }

    [JsonPropertyName("NoLocal")] public string NoLocal { get; set; }
    [JsonPropertyName("NoAlmacen")] public string NoAlmacen { get; set; }

    [JsonPropertyName("FlDefault")] public int? FlDefault { get; set; }
}

public partial class ArticuloStockModel
{
    [JsonPropertyName("NoLocalAndAlmacen")]
    public string NoLocalAndAlmacen => NoLocal + " - " + NoAlmacen;
}