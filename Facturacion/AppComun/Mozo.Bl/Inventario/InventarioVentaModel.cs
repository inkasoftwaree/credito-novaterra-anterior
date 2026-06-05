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
public partial class InventarioVentaModel : BaseModel
{

    [BasicAttr][JsonPropertyName("CoInventario")] public int? CoInventario { get; set; }
    [BasicAttr][JsonPropertyName("CoInventarioVenta")] public int? CoInventarioVenta { get; set; }

    [JsonPropertyName("NoSerie")] public string NoSerie { get; set; }

    [BasicAttr][JsonPropertyName("CoVenta")] public int? CoVenta { get; set; }

    [BasicAttr][JsonPropertyName("CoVentaDetalle")] public int? CoVentaDetalle { get; set; }

    [JsonPropertyName("CoArticulo")] public int? CoArticulo { get; set; }

    [JsonPropertyName("PqUnidadEntrada")] public decimal PqUnidadEntrada { get; set; }
    [JsonPropertyName("QtUnidadSalidaVenta")] public int? QtUnidadSalidaVenta { get; set; }
}

public partial class InventarioVentaModel
{


}