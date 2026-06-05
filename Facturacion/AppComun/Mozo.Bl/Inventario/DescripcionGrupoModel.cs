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
public partial class DescripcionGrupoModel : BaseModel
{
    [BasicAttr]
    [JsonPropertyName("CoDescripcionGrupo")]
    public int? CoDescripcionGrupo { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoTipo")]
    public int? CoTipo { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoFamilia")]
    public int? CoFamilia { get; set; }

    [JsonPropertyName("NuOrden")] public int? NuOrden { get; set; }
    [JsonPropertyName("NoGrupo")] public string NoGrupo { get; set; }
}

public partial class DescripcionGrupoModel
{
    [JsonPropertyName("NoTipo")] public string NoTipo { get; set; }
    [JsonPropertyName("NoFamilia")] public string NoFamilia { get; set; }
}