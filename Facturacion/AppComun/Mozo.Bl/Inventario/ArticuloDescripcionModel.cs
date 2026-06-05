using System.Text.Json.Serialization;

using static Mozo.Comun.Helper.Global.Glo;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	19/07/2022	Created
///</history>
namespace Mozo.Model.Inventario;

[Serializable]
public partial class ArticuloDescripcionModel : BaseModel
{
    [BasicAttr][JsonPropertyName("CoArticuloDescripcion")] public int? CoArticuloDescripcion { get; set; }
    [BasicAttr][JsonPropertyName("CoArticulo")] public int? CoArticulo { get; set; }
    [JsonPropertyName("CoDescripcion")] public int? CoDescripcion { get; set; }
    [JsonPropertyName("NoArticuloDescripcion")] public string NoArticuloDescripcion { get; set; }
}

public partial class ArticuloDescripcionModel
{
    [JsonPropertyName("Grupo")] public DescripcionGrupoModel Grupo { get; set; }
    [JsonPropertyName("Descripcion")] public DescripcionModel Descripcion { get; set; }
    [JsonPropertyName("CoFamilia")] public int? CoFamilia { get; set; }

}