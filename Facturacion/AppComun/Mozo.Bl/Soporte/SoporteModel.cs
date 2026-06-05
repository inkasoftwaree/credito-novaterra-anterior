using System.Text.Json.Serialization;

using Mozo.Model.Maestro;

using static Mozo.Comun.Helper.Global.Glo;

namespace Mozo.Model.Soporte;

[Serializable]
public partial class SoporteModel : BaseModel
{
    [BasicAttr]
    [JsonPropertyName("CoSoporte")]
    public int? CoSoporte { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoGrupo")]
    public int? CoGrupo { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoTipoSoporte")]
    public int? CoTipoSoporte { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoClasificacion")]
    public int? CoClasificacion { get; set; }

    [JsonPropertyName("CoSubClasificacion")]
    public int? CoSubClasificacion { get; set; }

    [JsonPropertyName("CoEntidad")] public int? CoUbicacion { get; set; }
    [JsonPropertyName("CoArea")] public int? CoArea { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoCliente")]
    public int? CoCliente { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoEspecialista")]
    public int? CoEspecialista { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoUsuarioRegistro")]
    public int? CoUsuarioRegistro { get; set; }

    [JsonPropertyName("FeInicioTarea")] public string FeInicioTarea { get; set; }
    [JsonPropertyName("FeLimite")] public string FeLimite { get; set; }
    [JsonPropertyName("FeCierre")] public string FeCierre { get; set; }
    [JsonPropertyName("FeCorreoEnviado")] public string FeCorreoEnviado { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoTipoTiempo")]
    public int? CoTipoTiempo { get; set; }

    [JsonPropertyName("NuDuracion")] public int? NuDuracion { get; set; }


    [JsonPropertyName("TxProblema")] public string TxProblema { get; set; }
    [JsonPropertyName("TxSoporte")] public string TxSoporte { get; set; }
    [JsonPropertyName("NoCcp")] public string NoCcp { get; set; }

    [JsonPropertyName("NoDocumentoReferencia")]
    public string NoDocumentoReferencia { get; set; }

    [JsonPropertyName("NoUrlCloud")] public string NoUrlCloud { get; set; }
}

public partial class SoporteModel
{
    #region Soporte

    [JsonPropertyName("FeCreIni")] public string FeCreIni { get; set; }
    [JsonPropertyName("FeCreFin")] public string FeCreFin { get; set; }
    [JsonPropertyName("SeguimientoCol")] public List<SeguimientoModel> SeguimientoCol { get; set; }
    [JsonPropertyName("NoGrupo")] public string NoGrupo { get; set; }
    [JsonPropertyName("NoDuracion")] public string NoDuracion { get; set; }
    [JsonPropertyName("NoTipoSoporte")] public string NoTipoSoporte { get; set; }
    [JsonPropertyName("NoClasificacion")] public string NoClasificacion { get; set; }

    [JsonPropertyName("NoSubClasificacion")]
    public string NoSubClasificacion { get; set; }

    [JsonPropertyName("NoEstado")] public string NoEstado { get; set; }

    #endregion Soporte

    #region UsuarioRegistro

    [JsonPropertyName("NoUsuarioAsignado")]
    public string NoUsuarioAsignado { get; set; }

    [JsonPropertyName("NoCorreoAsignado")] public string NoCorreoAsignado { get; set; }

    #endregion UsuarioRegistro

    #region UsuarioRegistro

    [JsonPropertyName("NoUsuarioRegistro")]
    public string NoUsuarioRegistro { get; set; }

    [JsonPropertyName("NoCorreoRegistro")] public string NoCorreoRegistro { get; set; }

    #endregion UsuarioRegistro

    #region UsuarioAtendido

    [JsonPropertyName("UsuAtendido")] public PersonaModel UsuAtendido { get; set; }
    [JsonPropertyName("Entidad")] public EntidadModel Entidad { get; set; }
    [JsonPropertyName("Area")] public AreaModel Area { get; set; }
    [JsonPropertyName("Cargo")] public CargoModel Cargo { get; set; }

    #endregion UsuarioAtendido



    #region Estadistica

    [JsonPropertyName("QtSoporte")] public int? QtSoporte { get; set; }

    [BasicAttr]
    [JsonPropertyName("QtDia")]
    public int? QtDia { get; set; }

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
    [JsonPropertyName("CoGrupoDesarrollo")]
    public int? CoGrupoDesarrollo { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoGrupoSoporte")]
    public int? CoGrupoSoporte { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoGrupoEstadistica")]
    public int? CoGrupoEstadistica { get; set; }

    #endregion Estadistica
}