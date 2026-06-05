using System.Text.Json.Serialization;
using static Mozo.Comun.Helper.Global.Glo;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	09/09/2022	Created
///</history>
namespace Mozo.Model.Inventario
{
    [Serializable()]
    public partial class ArticuloNormaModel : BaseModel
    {

        [BasicAttr][JsonPropertyName("CoSegmentoGrupo")] public int? CoSegmentoGrupo { get; set; }
        [BasicAttr][JsonPropertyName("CoSegmento")] public int? CoSegmento { get; set; }
        [BasicAttr][JsonPropertyName("CoFamilia")] public int? CoFamilia { get; set; }
        [BasicAttr][JsonPropertyName("CoClase")] public int? CoClase { get; set; }
        [BasicAttr][JsonPropertyName("CoArticuloNorma")] public int? CoArticuloNorma { get; set; }
        [JsonPropertyName("NoArticuloNorma")] public string NoArticuloNorma { get; set; }
        [JsonPropertyName("NoArticuloNormaSimple")] public string NoArticuloNormaSimple { get; set; }
        [JsonPropertyName("CoSunat")] public string CoSunat { get; set; }
        [JsonPropertyName("FlGeneral")] public int? FlGeneral { get; set; }
    }
    public partial class ArticuloNormaModel
    {
        [JsonPropertyName("NoSegmentoGrupo")] public string NoSegmentoGrupo { get; set; }
        [JsonPropertyName("NoSegmento")] public string NoSegmento { get; set; }
        [JsonPropertyName("NoFamilia")] public string NoFamilia { get; set; }
        [JsonPropertyName("NoClase")] public string NoClase { get; set; }

        [JsonPropertyName("Filter")] public FilterModel Filter { get; set; }

    }
}