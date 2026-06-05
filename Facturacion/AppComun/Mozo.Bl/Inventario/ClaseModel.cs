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
    public partial class ClaseModel : BaseModel
    {
        [BasicAttr][JsonPropertyName("CoSegmentoGrupo")][Required(ErrorMessage = "Seleccione el Grupo del Segmento")] public int? CoSegmentoGrupo { get; set; }
        [BasicAttr][JsonPropertyName("CoSegmento")][Required(ErrorMessage = "Seleccione el Segmento")] public int? CoSegmento { get; set; }
        [BasicAttr][JsonPropertyName("CoFamilia")][Required(ErrorMessage = "Seleccione la Familia")] public int? CoFamilia { get; set; }
        [BasicAttr][JsonPropertyName("CoClase")] public int? CoClase { get; set; }
        [JsonPropertyName("NoClase")][Required(ErrorMessage = "Ingrese el nombre de la Clase")] public string? NoClase { get; set; }
        [JsonPropertyName("CoSunat")] public string? CoSunat { get; set; }
        [JsonPropertyName("NoClaseSimple")] public string? NoClaseSimple { get; set; }
    }
    public partial class ClaseModel
    {
        [JsonPropertyName("NoSegmentoGrupo")] public string? NoSegmentoGrupo { get; set; }
        [JsonPropertyName("NoSegmento")] public string? NoSegmento { get; set; }
        [JsonPropertyName("NoFamilia")] public string? NoFamilia { get; set; }

        [JsonPropertyName("Filter")] public FilterModel? Filter { get; set; }

    }
}