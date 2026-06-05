using System.Text.Json.Serialization;

using static Mozo.Comun.Helper.Global.Glo;

namespace Mozo.Model.Seguridad;

[Serializable]
public class SubPaginaModel : BaseModel
{
    [BasicAttr]
    [JsonPropertyName("NuOrden")]
    public int? NuOrden { get; set; }

    [JsonPropertyName("NoMenu")] public string NoMenu { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoPagina")]
    public int? CoPagina { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoPersona")]
    public int? CoPersona { get; set; }

    [JsonPropertyName("TxDescripcion")] public string TxDescripcion { get; set; }


    [BasicAttr]
    [JsonPropertyName("CoMenu")]
    public int? CoMenu { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoPaginaPadre")]
    public int? CoPaginaPadre { get; set; }


    [JsonPropertyName("NoOpcion")] public string NoOpcion { get; set; }

    [JsonPropertyName("NoParametro")] public string NoParametro { get; set; }


    [JsonPropertyName("NoControlador")] public string NoControlador { get; set; }
    [JsonPropertyName("NoAccion")] public string NoAccion { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoArea")]
    public int? CoArea { get; set; }

    [JsonPropertyName("PaginaFlotanteCol")]
    public List<PaginaFlotanteModel> PaginaFlotanteCol { get; set; }

    [JsonPropertyName("ServicioWebCol")] public List<ServicioWebModel> ServicioWebCol { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoModulo")]
    public int? CoModulo { get; set; }

    [JsonPropertyName("NoModuloDescripcion")]
    public string NoModuloDescripcion { get; set; }

    [JsonPropertyName("NoArea")] public string NoArea { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoTipoPagina")]
    public int? CoTipoPagina { get; set; }
}