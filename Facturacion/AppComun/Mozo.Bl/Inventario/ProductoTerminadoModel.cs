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
public class ProductoTerminadoModel : BaseModel
{
    [BasicAttr]
    [JsonPropertyName("CoProductoTerminado")]
    public int? CoProductoTerminado { get; set; }

    [BasicAttr]
    [JsonPropertyName("NuOrden")]
    public int? NuOrden { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoArticuloPadre")]
    public int? CoArticuloPadre { get; set; }

    [JsonPropertyName("CoArticulo")] public int? CoArticulo { get; set; }
    [JsonPropertyName("QtArticulo")] public int? QtArticulo { get; set; }
}