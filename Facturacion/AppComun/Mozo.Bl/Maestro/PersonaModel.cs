using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

using Mozo.Comun.Helper.Enu;
using Mozo.Model.Seguridad;

using static Mozo.Comun.Helper.Global.Glo;

namespace Mozo.Model.Maestro;

[Serializable]
public partial class EntidadModel : BaseModel
{
    [JsonPropertyName("NoEntidad")] public string? NoEntidad { get; set; }
    [JsonPropertyName("NoDireccion")] public string? NoDireccion { get; set; }
}

[Serializable]
public partial class PersonaModel : BaseModel
{
    public PersonaModel()
    {

    }
    public PersonaModel(TipoSeleccionModel? tipoPersona)
    {
        CoModulo = tipoPersona.CoModulo;
        CoTipoPersona = tipoPersona.CoTipoPersona;
        CoEmpresa = tipoPersona.CoEmpresa;
        Filter = new();
        Filter.CoModulo = tipoPersona.CoModulo;
        Filter.CoTipoPersona = tipoPersona.CoTipoPersona;
        Filter.CoEmpresa = tipoPersona.CoEmpresa;
        NoFuncion = tipoPersona.TxTitulo;
        TipoPersona = tipoPersona;
    }

    [BasicAttr][JsonPropertyName("CoPersona")] public int? CoPersona { get; set; }
    [JsonPropertyName("CoTipoDocumento")][Required(ErrorMessage = "Seleccione el tipo de documento")] public int? CoTipoDocumento { get; set; }
    [BasicAttr][JsonPropertyName("NuDocumento")][Required(ErrorMessage = "Ingrese el Número de Documento")] public string? NuDocumento { get; set; }
    [BasicAttr][JsonPropertyName("NoPersona")][Required(ErrorMessage = "Ingrese el Nombre de la Persona")] public string? NoPersona { get; set; }
    [BasicAttr][JsonPropertyName("NoApellidoP")] public string? NoApellidoP { get; set; }
    [BasicAttr][JsonPropertyName("NoApellidoM")] public string? NoApellidoM { get; set; }
    [JsonPropertyName("FeAlta")] public string? FeAlta { get; set; }
    [JsonPropertyName("NoDireccion")] public string? NoDireccion { get; set; }
    [JsonPropertyName("NoCodigoPostal")] public string? NoCodigoPostal { get; set; }
    [JsonPropertyName("CoEstadoCivil")] public int? CoEstadoCivil { get; set; }
    [JsonPropertyName("NoReferencia")] public string? NoReferencia { get; set; }
    [JsonPropertyName("TxDescripcion")] public string? TxDescripcion { get; set; }
    [BasicAttr][JsonPropertyName("CoProfesion")] public int? CoProfesion { get; set; }
    [BasicAttr][JsonPropertyName("CoArea")] public int? CoArea { get; set; }
    [BasicAttr][JsonPropertyName("CoEntidad")] public int? CoEntidad { get; set; }
    [JsonPropertyName("CoCargo")] public int? CoCargo { get; set; }
    [JsonPropertyName("CoSexo")] public int? CoSexo { get; set; }
    [JsonPropertyName("SsIngresoMensual")] public decimal? SsIngresoMensual { get; set; }
    [JsonPropertyName("CoRubro")] public int? CoRubro { get; set; }
    [JsonPropertyName("FeNacimiento")] public string? FeNacimiento { get; set; }
}

public partial class PersonaModel
{
    [BasicAttr][JsonPropertyName("TipoPersona")] public TipoSeleccionModel? TipoPersona { get; set; }

    #region Field join table primary
    [JsonPropertyName("NoNombreCompleto")] public string? NoNombreCompleto => NoPersona != null ? string.Concat(NoPersona, " ", NoApellidoP, " ", NoApellidoM) : null;

    [JsonPropertyName("NoDocumento")] public string? NoDocumento => NuDocumento != null ? string.Concat(NoTipoDocumentoSigla, " ", NuDocumento) : null;

    [JsonPropertyName("Entidad")] public EntidadModel? Entidad { get; set; }
    [JsonPropertyName("Area")] public AreaModel? Area { get; set; }
    [JsonPropertyName("Cargo")] public CargoModel? Cargo { get; set; }
    [JsonPropertyName("NoProfesion")] public string? NoProfesion { get; set; }
    [JsonPropertyName("NoEstadoCivil")] public string? NoEstadoCivil { get; set; }
    [JsonPropertyName("NoRubro")] public string? NoRubro { get; set; }


    [BasicAttr][JsonPropertyName("CoTipoPersona")] public int? CoTipoPersona { get; set; }
    [JsonPropertyName("NoTipoPersona")] public string? NoTipoPersona { get; set; }



    #endregion
    #region Field execption
    public string Area_NoArea { get; set; }
    public string Area_NoSigla { get; set; }
    public string Cargo_NoCargo { get; set; }

    #endregion

    [JsonPropertyName("Permiso")] public PermisoModel? Permiso { get; set; }
    [JsonPropertyName("Ingreso")] public IngresoModel? Ingreso { get; set; }


    [JsonPropertyName("Filter")] public FilterModel? Filter { get; set; }


    [JsonPropertyName("NoArchivoEmpresa")] public string? NoArchivoEmpresa { get; set; }

    [JsonPropertyName("NoExtensionEmpresa")] public string? NoExtensionEmpresa { get; set; }
    [BasicAttr][JsonPropertyName("CoModulo")] public int? CoModulo { get; set; }



    [JsonPropertyName("SocialLst")] public IEnumerable<SocialModel> SocialLst { get; set; }
    [JsonPropertyName("TipoPersonaCol")] public List<TipoPersonaModel> TipoPersonaCol { get; set; }




    //*Begin: Seguridad*//
    [JsonPropertyName("CoIngreso")] public int? CoIngreso { get; set; }
    [JsonPropertyName("FlSimpleView")] public bool FlSimpleView { get; set; }
    [JsonPropertyName("FlCreateItem")] public bool FlCreateItem { get; set; }
    //*End: Seguridad*//


    [BasicAttr][JsonPropertyName("CoPersonaPadre")] public int? CoPersonaPadre { get; set; }
    [BasicAttr][JsonPropertyName("CoPersonaHijo")] public int? CoPersonaHijo { get; set; }
    [BasicAttr][JsonPropertyName("CoTipoDescendiente")] public int? CoTipoDescendiente { get; set; }
    [BasicAttr][JsonPropertyName("CoPersonaDescendiente")] public int? CoPersonaDescendiente { get; set; }
    [JsonPropertyName("NoTipoDescendiente")] public string? NoTipoDescendiente { get; set; }



}