namespace Mozo.Entity;

public class BaseEntity
{
    //**Begin Login**//
    public int? CoEmpresa { get; set; }

    public int? CoUsuarioLogin { get; set; }
    //**End Login**//

    //**Begin Audity**//
    public string FeCre { get; set; }
    public string FlSitReg { get; set; }
    public int? CoEstReg { get; set; }

    public string NoEstReg { get; set; }
    //**End Audity**//

    //**Begin State**//
    public int? CoEstadoPagina { get; set; }
    public int? NuPagina { get; set; }

    public string NoFuncion { get; set; }
    public string NoInputSearch { get; set; }
    //**End State**//

    //**Begin Other**//
    public string NoTipoDocumento { get; set; }
    public string NoTipoDocumentoSigla { get; set; }
    public string NoEmpresa { get; set; }
    public string NoEmpresaCorto { get; set; }
    public string NoArchivo { get; set; }

    public string NoExtension { get; set; }

    public string NoCorreoElectronico { get; set; }

    public string NoTelefonoFijo { get; set; }
    public string NoTelefonoMovil { get; set; }
    //**End Other**//

    //**Begin Ubigeo**//
    public string CoDepartamento { get; set; }
    public string CoProvincia { get; set; }
    public string CoDistrito { get; set; }
    public string CoUbigeo { get; set; }
    public string NoDepartamento { get; set; }
    public string NoProvincia { get; set; }

    public string NoDistrito { get; set; }
    //**End Ubigeo**//

    //**Begin Paging**//
    public int? PageSize { get; set; }
    public int? PageIndex { get; set; }

    public int? RowsCount { get; set; }
    //**End Paging**//
}