using System.Text.Json.Serialization;

using static Mozo.Comun.Helper.Global.Glo;

///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	07-05-2020	Created
///</history>
namespace Mozo.Model.Empresa;

[Serializable]
public partial class ServicioModel : BaseModel
{
    [BasicAttr][JsonPropertyName("CoServicio")] public int? CoServicio { get; set; }
    [BasicAttr][JsonPropertyName("CoTipo")] public int? CoTipo { get; set; }
    [JsonPropertyName("FlMuestraImagen")] public int? FlMuestraImagen { get; set; }
    [BasicAttr][JsonPropertyName("CoSubTipo")] public int? CoSubTipo { get; set; }
    [JsonPropertyName("NoTitulo")] public string NoTitulo { get; set; }
    [JsonPropertyName("TxDescripcion")] public string TxDescripcion { get; set; }
    [JsonPropertyName("TxDescripcionCorta")] public string TxDescripcionCorta { get; set; }
    //[JsonPropertyName("Archivo")] public ArchivoModel Archivo { get; set; }
}

public partial class ServicioModel : BaseModel
{
    [BasicAttr][JsonPropertyName("NuOrden")] public int? NuOrden { get; set; }

    [BasicAttr][JsonPropertyName("NuSubOrden")] public int? NuSubOrden { get; set; }

    [JsonPropertyName("NoDescripcionTipo")] public string NoDescripcionTipo { get; set; }

    [JsonPropertyName("NoDescripcionSubTipo")] public string NoDescripcionSubTipo { get; set; }

    [JsonPropertyName("NoSubTipo")] public string NoSubTipo { get; set; }
    [JsonPropertyName("NoTipo")] public string NoTipo { get; set; }

    [JsonPropertyName("ServicioCaracteristicaLst")] public List<ServicioCaracteristicaModel> ServicioCaracteristicaLst { get; set; }
    [JsonPropertyName("PreguntaLst")] public List<PreguntaModel> PreguntaLst { get; set; }
}