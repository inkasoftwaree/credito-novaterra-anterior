using System.Text.Json.Serialization;

using static Mozo.Comun.Helper.Global.Glo;

///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	22/05/2022	Created
///</history>
namespace Mozo.Model.Inventario;

[Serializable]
public class ArticuloImagenModel : BaseModel
{
    [BasicAttr]
    [JsonPropertyName("CoArticulo")]
    public int? CoArticulo { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoArticuloImagen")]
    public int? CoArticuloImagen { get; set; }

    [BasicAttr]
    [JsonPropertyName("NuOrden")]
    public int? NuOrden { get; set; }

    [JsonPropertyName("TxDescripcion")] public string TxDescripcion { get; set; }
    [JsonPropertyName("NoUrl")] public string NoUrl { get; set; }

    [JsonPropertyName("CoTipoArticuloImagen")]
    public int? CoTipoArticuloImagen { get; set; }
}