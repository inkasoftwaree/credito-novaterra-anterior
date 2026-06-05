using Mozo.Model.Seguridad;
using System.Text.Json.Serialization;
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
    [BasicAttr][JsonPropertyName("CoProyecto")] public int? CoProyecto { get; set; }

    [BasicAttr][JsonPropertyName("CoEtapa")] public int? CoEtapa { get; set; }

    [JsonPropertyName("NoEtapa")] public string NoEtapa { get; set; }

    [JsonPropertyName("NuArea")] public decimal? NuArea { get; set; }
    [JsonPropertyName("NuTEA")] public decimal? NuTEA { get; set; }

    [JsonPropertyName("NuTEM")] public decimal? NuTEM { get; set; }
    [JsonPropertyName("NoLimiteNorte")] public string NoLimiteNorte { get; set; }
    [JsonPropertyName("NoLimiteEste")] public string NoLimiteEste { get; set; }
    [JsonPropertyName("NoLimiteSur")] public string NoLimiteSur { get; set; }
    [JsonPropertyName("NoLimiteOeste")] public string NoLimiteOeste { get; set; }

    [JsonPropertyName("SsBono")] public decimal? SsBono { get; set; }
}

public partial class EtapaModel : BaseModel
{
    [JsonPropertyName("Proyecto")] public ProyectoModel Proyecto { get; set; }
    [JsonPropertyName("Empresa")] public EmpresaModel Empresa { get; set; }
}