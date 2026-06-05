using Mozo.Entity.Seguridad;
namespace Mozo.Entity.Maestro;

public partial class EntidadEntity : BaseEntity
{
    public string NoEntidad { get; set; }
    public string NoDireccion { get; set; }
}

public partial class PersonaEntity : BaseEntity
{
    public int? CoPersona { get; set; }
    public int? CoTipoDocumento { get; set; }
    public string NuDocumento { get; set; }
    public string NoPersona { get; set; }
    public string NoApellidoP { get; set; }
    public string NoApellidoM { get; set; }
    public string FeAlta { get; set; }
    public string NoDireccion { get; set; }
    public string NoCodigoPostal { get; set; }
    public int? CoEstadoCivil { get; set; }
    public string NoReferencia { get; set; }
    public string TxDescripcion { get; set; }
    public int? CoProfesion { get; set; }
    public int? CoArea { get; set; }
    public int? CoEntidad { get; set; }
    public int? CoCargo { get; set; }
    public int? CoSexo { get; set; }
    public decimal? SsIngresoMensual { get; set; }
    public int? CoRubro { get; set; }
    public string FeNacimiento { get; set; }
}

public partial class PersonaEntity
{
    #region Field join table primary

    public EntidadEntity Entidad { get; set; }
    public AreaEntity Area { get; set; }
    public CargoEntity Cargo { get; set; }
    public string NoProfesion { get; set; }
    public string NoEstadoCivil { get; set; }
    public string NoRubro { get; set; }

    public int? CoTipoPersona { get; set; }
    public string NoTipoPersona { get; set; }

    #endregion

    #region Field execption
    public string Area_NoArea { get; set; }
    public string Area_NoSigla { get; set; }
    public string Cargo_NoCargo { get; set; }

    #endregion

    public PermisoEntity Permiso { get; set; }

    public int? CoModulo { get; set; }


    public FilterEntity Filter { get; set; }



    //*Begin: Seguridad*//
    public int? CoIngreso { get; set; }
    public bool FlSimpleView { get; set; }
    public bool FlCreateItem { get; set; }


    //*End: Seguridad*//


    public int? CoPersonaPadre { get; set; }


    public int? CoPersonaHijo { get; set; }


    public int? CoTipoDescendiente { get; set; }


    public int? CoPersonaDescendiente { get; set; }
    //[JsonPropertyName("flPersonaDescendiente")] public int? flPersonaDescendiente { get; set; }


}