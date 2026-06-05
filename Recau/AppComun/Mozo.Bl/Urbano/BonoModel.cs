using System.Text.Json.Serialization;
using static Mozo.Comun.Helper.Global.Glo;

///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	30/06/2022	Created
///</history>
namespace Mozo.Model.Urbano;

[Serializable]
public partial class BonoModel : BaseModel
{
    [BasicAttr][JsonPropertyName("CoBono")] public int? CoBono { get; set; }
    [JsonPropertyName("FeBono")] public string FeBono { get; set; }
    [JsonPropertyName("SsBono")] public decimal? SsBono { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoEntidad")]
    public int? CoEntidad { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoTipoBono")]
    public int? CoTipoBono { get; set; }

    [BasicAttr]
    [JsonPropertyName("FlBonoActual")]
    public int? FlBonoActual { get; set; }
}

public partial class BonoModel
{
    [JsonPropertyName("NoTipoBono")] public string NoTipoBono { get; set; }


    public string NoBonoDescripcion => SsBono.NumFormat() + " - " + NoNombreCompleto + " " + NoTipoBono;

    [JsonPropertyName("NuDocumento")] public string NuDocumento { get; set; }
    [JsonPropertyName("NoPersona")] public string NoPersona { get; set; }
    [JsonPropertyName("NoApellidoP")] public string NoApellidoP { get; set; }
    [JsonPropertyName("NoApellidoM")] public string NoApellidoM { get; set; }

    public string NoNombreCompleto =>
        NoPersona != null ? string.Concat(NoPersona, " ", NoApellidoP, " ", NoApellidoM) : null;
}