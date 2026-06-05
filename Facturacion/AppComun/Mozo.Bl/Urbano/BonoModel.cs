using System.ComponentModel.DataAnnotations;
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
    [JsonPropertyName("FeBono")] public string? FeBono { get; set; }
    [JsonPropertyName("SsBono")][Required(ErrorMessage = "Ingrese Monto del Bono")] public decimal? SsBono { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoEntidad")]
    [Required(ErrorMessage = "Seleccione la Entidad")] public int? CoEntidad { get; set; }

    [BasicAttr]
    [Required(ErrorMessage = "Seleccione el tipo de Bono")]
    [JsonPropertyName("CoTipoBono")] public int? CoTipoBono { get; set; }

    [BasicAttr]
    [JsonPropertyName("FlBonoActual")]
    public int? FlBonoActual { get; set; }
}

public partial class BonoModel
{
    [JsonPropertyName("NoTipoBono")] public string? NoTipoBono { get; set; }


    //public string NoBonoDescripcion => SsBono != null ? SsBono.NumFormat() + " - " + NoNombreCompleto + " (" + NoTipoBono + ")" : "";
    public string NoBonoDescripcion => SsBono != null ? SsBono.NumFormat() : "0.00";

    [JsonPropertyName("NuDocumento")] public string? NuDocumento { get; set; }
    [JsonPropertyName("NoPersona")] public string? NoPersona { get; set; }
    [JsonPropertyName("NoApellidoP")] public string? NoApellidoP { get; set; }
    [JsonPropertyName("NoApellidoM")] public string? NoApellidoM { get; set; }

    public string? NoNombreCompleto =>
        NoPersona != null ? string.Concat(NoPersona, " ", NoApellidoP, " ", NoApellidoM) : null;
}