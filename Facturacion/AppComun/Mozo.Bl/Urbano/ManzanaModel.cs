using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

using static Mozo.Comun.Helper.Global.Glo;

///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	21/12/2021	Created
///</history>
namespace Mozo.Model.Urbano;

[Serializable]
public partial class ManzanaModel : BaseModel
{
    [BasicAttr]
    [JsonPropertyName("CoProyecto")]
    [Required(ErrorMessage = "Seleccione el Proyecto")]
    public int? CoProyecto { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoEtapa")]
    [Required(ErrorMessage = "Seleccione el Etapa")]
    public int? CoEtapa { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoManzana")]
    public int? CoManzana { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoTipoManzana")]
    public int? CoTipoManzana { get; set; }


    [JsonPropertyName("NoManzana")][Required(ErrorMessage = "Ingrese Manzana")] public string? NoManzana { get; set; }

    [JsonPropertyName("BlPlano")] public string? BlPlano { get; set; }
}
public partial class ManzanaModel
{
    [JsonPropertyName("NoManzana2")] public string? NoManzana2 { get; set; }

    [JsonPropertyName("NoTipoManzana")] public string? NoTipoManzana { get; set; }

    [JsonPropertyName("LoteLst")] public List<LoteModel>? LoteLst { get; set; }

    [JsonPropertyName("Plano")] public PlanoModel? Plano { get; set; }

    [JsonPropertyName("QtLote")] public int? QtLote { get; set; }
}