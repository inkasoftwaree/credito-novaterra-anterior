using System.Text.Json.Serialization;

using static Mozo.Comun.Helper.Global.Glo;

namespace Mozo.Model.Soporte;

[Serializable]
public class EstadisticaModel : BaseModel
{
    [JsonPropertyName("NoEstado")] public string NoEstado { get; set; }
    [JsonPropertyName("NoTipoSoporte")] public string NoTipoSoporte { get; set; }

    [JsonPropertyName("NoClasificacion")] public string NoClasificacion { get; set; }

    //[JsonPropertyName("TxDescripcion")] public string TxDescripcion { get; set; }
    [JsonPropertyName("TxProblema")] public string TxProblema { get; set; }

    [JsonPropertyName("NoSubClasificacion")]
    public string NoSubClasificacion { get; set; }

    [JsonPropertyName("NoGrupo")] public string NoGrupo { get; set; }
    [JsonPropertyName("FeIngreso")] public string FeIngreso { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoClasificacion")]
    public int? CoClasificacion { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoSoporteDetalle")]
    public int? CoSoporteDetalle { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoSubClasificacion")]
    public int? CoSubClasificacion { get; set; }

    [BasicAttr]
    [JsonPropertyName("QtGrupoSoporte")]
    public int? QtGrupoSoporte { get; set; }

    [BasicAttr]
    [JsonPropertyName("QtGrupoDesarrollo")]
    public int? QtGrupoDesarrollo { get; set; }

    [BasicAttr]
    [JsonPropertyName("QtGrupoEstadistica")]
    public int? QtGrupoEstadistica { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoGrupo")]
    public int? CoGrupo { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoGrupoDesarrollo")]
    public int? CoGrupoDesarrollo { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoGrupoSoporte")]
    public int? CoGrupoSoporte { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoGrupoEstadistica")]
    public int? CoGrupoEstadistica { get; set; }

    [BasicAttr]
    [JsonPropertyName("QtDia")]
    public int? QtDia { get; set; }

    [BasicAttr]
    [JsonPropertyName("QtSoporte")]
    public int? QtSoporte { get; set; }

    [JsonPropertyName("AreaCol")] public List<SoporteModel> AreaCol { get; set; }


    [JsonPropertyName("ClasificacionCol")] public List<SoporteModel> ClasificacionCol { get; set; }

    [JsonPropertyName("DiaCol")] public List<SoporteModel> DiaCol { get; set; }

    [JsonPropertyName("DuracionCol")] public List<SoporteModel> DuracionCol { get; set; }
    [JsonPropertyName("EstadoCol")] public List<SoporteModel> EstadoCol { get; set; }

    [JsonPropertyName("ProblemaCol")] public List<SoporteModel> ProblemaCol { get; set; }

    [JsonPropertyName("TipoSoporteCol")] public List<SoporteModel> TipoSoporteCol { get; set; }
}