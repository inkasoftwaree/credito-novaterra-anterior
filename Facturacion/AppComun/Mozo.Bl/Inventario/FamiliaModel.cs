using System.ComponentModel.DataAnnotations;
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
    public partial class FamiliaModel : BaseModel
    {
        [BasicAttr][JsonPropertyName("CoSegmentoGrupo")][Required(ErrorMessage = "Selecione el Grupo del Segmento")] public int? CoSegmentoGrupo { get; set; }
        [BasicAttr][JsonPropertyName("CoSegmento")][Required(ErrorMessage = "Seleccione el Segmento")] public int? CoSegmento { get; set; }
        [BasicAttr][JsonPropertyName("CoFamilia")] public int? CoFamilia { get; set; }
        [JsonPropertyName("NoFamilia")][Required(ErrorMessage = "Ingrese el nombre de la Familia")] public string? NoFamilia { get; set; }
        [JsonPropertyName("CoSunat")] public string? CoSunat { get; set; }
        [JsonPropertyName("NoFamiliaSimple")] public string? NoFamiliaSimple { get; set; }
    }
    public partial class FamiliaModel
    {
        [JsonPropertyName("NoSegmentoGrupo")] public string? NoSegmentoGrupo { get; set; }
        [JsonPropertyName("NoSegmento")] public string? NoSegmento { get; set; }

        [JsonPropertyName("Filter")] public FilterModel? Filter { get; set; }
    }
}