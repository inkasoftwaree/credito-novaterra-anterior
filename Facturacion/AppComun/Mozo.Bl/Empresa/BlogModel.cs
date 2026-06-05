using System.Text.Json.Serialization;

using static Mozo.Comun.Helper.Global.Glo;

///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	25-04-2020	Created
///</history>
namespace Mozo.Model.Empresa;

[Serializable]
public partial class BlogModel : BaseModel
{
    [BasicAttr]
    [JsonPropertyName("CoAutor")]
    public int? CoAutor { get; set; }

    [JsonPropertyName("FeBlog")] public string FeBlog { get; set; }
    [JsonPropertyName("NoServicio")] public string NoServicio { get; set; }
    [JsonPropertyName("NoSubServicio")] public string NoSubServicio { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoServicio")]
    public int? CoServicio { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoSubServicio")]
    public int? CoSubServicio { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoBlog")]
    public int? CoBlog { get; set; }

    [JsonPropertyName("NoTitulo")] public string NoTitulo { get; set; }
    [JsonPropertyName("TxBlog")] public string TxBlog { get; set; }

    [JsonPropertyName("NoIdeaCentral")] public string NoIdeaCentral { get; set; }

    //[JsonPropertyName("ArchivoCol")] public List<ArchivoModel> ArchivoCol { get; set; }
    [JsonPropertyName("Archivo")] public ArchivoModel Archivo { get; set; }

    [JsonPropertyName("NoAutor")] public string NoAutor { get; set; }

    [JsonPropertyName("NoPersona")] public string NoPersona { get; set; }
    [JsonPropertyName("NoApellidoP")] public string NoApellidoP { get; set; }

    [JsonPropertyName("NoApellidoM")] public string NoApellidoM { get; set; }

    //[JsonPropertyName("NoNombreCompleto")]
    public string NoNombreCompleto => string.Concat(NoPersona, " ", NoApellidoP, " ", NoApellidoM);
}

public partial class BlogModel
{
    [JsonPropertyName("QtMensaje")] public int? QtMensaje { get; set; }
    [JsonPropertyName("QtSubServicio")] public int? QtSubServicio { get; set; }
    [JsonPropertyName("QtServicio")] public int? QtServicio { get; set; }
    [JsonPropertyName("QtTop")] public int? QtTop { get; set; }
}