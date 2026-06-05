using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

using Mozo.Model.Seguridad;

using static Mozo.Comun.Helper.Global.Glo;

///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	16/11/2021	Created
///</history>
namespace Mozo.Model.Urbano;

[Serializable]
public partial class EtapaModel : BaseModel
{
    [BasicAttr][JsonPropertyName("CoProyecto")][Required(ErrorMessage = "Seleccione el Proyecto")] public int? CoProyecto { get; set; }

    [BasicAttr][JsonPropertyName("CoEtapa")] public int? CoEtapa { get; set; }

    [JsonPropertyName("NoEtapa")][Required(ErrorMessage = "Ingrese el nombre de la Etapa")] public string? NoEtapa { get; set; }

    [JsonPropertyName("NuArea")] public decimal? NuArea { get; set; }
    [JsonPropertyName("PqTEA")] public decimal? PqTEA { get; set; }
    [JsonPropertyName("PqITF")] public decimal? PqITF { get; set; }

    [JsonPropertyName("PqTEM")] public decimal? PqTEM { get; set; }
    [JsonPropertyName("NoLimiteNorte")] public string? NoLimiteNorte { get; set; }
    [JsonPropertyName("NoLimiteEste")] public string? NoLimiteEste { get; set; }
    [JsonPropertyName("NoLimiteSur")] public string? NoLimiteSur { get; set; }
    [JsonPropertyName("NoLimiteOeste")] public string? NoLimiteOeste { get; set; }

    [JsonPropertyName("SsBono")] public decimal? SsBono { get; set; }
}

public partial class EtapaModel : BaseModel
{
    [JsonPropertyName("Proyecto")] public ProyectoModel Proyecto { get; set; }
    [JsonPropertyName("Empresa")] public EmpresaModel Empresa { get; set; }
}