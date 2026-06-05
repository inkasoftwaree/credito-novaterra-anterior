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
public partial class DescripcionModel : BaseModel
{
    [BasicAttr][JsonPropertyName("CoDescripcion")] public int? CoDescripcion { get; set; }

    [BasicAttr][JsonPropertyName("NuOrden")] public int? NuOrden { get; set; }
    [JsonPropertyName("NoDescripcion")] public string NoDescripcion { get; set; }
    [BasicAttr][JsonPropertyName("CoDescripcionGrupo")] public int? CoDescripcionGrupo { get; set; }
    [BasicAttr][JsonPropertyName("CoTipoDato")] public int? CoTipoDato { get; set; }
    [BasicAttr][JsonPropertyName("FlMostrar")] public int? FlMostrar { get; set; }
}

//NoFamilia
public partial class DescripcionModel
{
    [BasicAttr][JsonPropertyName("Grupo")] public DescripcionGrupoModel? Grupo { get; set; }
    [JsonPropertyName("NoSegmentoGrupo")] public string? NoSegmentoGrupo { get; set; }
    [JsonPropertyName("NoSegmento")] public string? NoSegmento { get; set; }
    [JsonPropertyName("NoFamilia")] public string? NoFamilia { get; set; }
    [BasicAttr][JsonPropertyName("CoFamilia")] public int? CoFamilia { get; set; }
    [BasicAttr][JsonPropertyName("CoSegmentoGrupo")] public int? CoSegmentoGrupo { get; set; }
    [BasicAttr][JsonPropertyName("CoSegmento")] public int? CoSegmento { get; set; }
}