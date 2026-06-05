using System.Text.Json.Serialization;

using static Mozo.Comun.Helper.Global.Glo;

///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	21/09/2021	Created
///</history>
namespace Mozo.Model.Inventario;

[Serializable]
public partial class InventarioModel : BaseModel
{
    [BasicAttr][JsonPropertyName("CoInventario")] public int? CoInventario { get; set; }

    [BasicAttr][JsonPropertyName("CoCompra")] public int? CoCompra { get; set; }

    [BasicAttr][JsonPropertyName("CoCompraDetalle")] public int? CoCompraDetalle { get; set; }

    [BasicAttr][JsonPropertyName("CoArticulo")] public int? CoArticulo { get; set; }

    [JsonPropertyName("QtUnidadEntrada")] public int? QtUnidadEntrada { get; set; }
    [JsonPropertyName("QtUnidadSalida")] public int? QtUnidadSalida { get; set; }
    [JsonPropertyName("QtUnidadSalidaVenta")] public int? QtUnidadSalidaVenta { get; set; }
    [JsonPropertyName("CoLocal")] public int? CoLocal { get; set; }
    [JsonPropertyName("CoAlmacen")] public int? CoAlmacen { get; set; }

    [JsonPropertyName("NoSerie")] public string? NoSerie { get; set; }
}
public partial class InventarioModel
{
    [JsonPropertyName("NoLocal")] public string? NoLocal { get; set; }
    [JsonPropertyName("NoAlmacen")] public string? NoAlmacen { get; set; }

}