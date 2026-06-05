using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

using Mozo.Model.Seguridad;

using static Mozo.Comun.Helper.Global.Glo;

namespace Mozo.Model;

[Serializable]
public class BaseModel : ICloneable
{

    //**End Ubigeo**//

    //**Begin Paging**//

    //GlobalSessionl User { get; set; }
    //**Begin Login**//
    public object Clone()
    {
        return this.MemberwiseClone();
    }

    private int? _CoEmpresa;

    [Key]
    [BasicAttr]
    [JsonPropertyName("CoEmpresa")]
    [Required(ErrorMessage = "Ingrese Empresa")]
    public int? CoEmpresa
    {
        get
        {
            if (_CoEmpresa != null)
            {
                return _CoEmpresa;
            }
            else
            {
                return GlobalWin.Credential?.CoEmpresa;
            }
        }
        set
        {

            _CoEmpresa = value;
        }
    }

    private int? _CoUsuarioLogin;
    [JsonPropertyName("CoUsuarioLogin")]
    public int? CoUsuarioLogin
    {
        get
        {
            if (_CoUsuarioLogin != null)
            {
                return _CoUsuarioLogin;
            }
            else
            {
                return GlobalWin.Credential?.CoPersona;
            }
        }
        set
        {

            _CoUsuarioLogin = value;
        }
    }

    //**End Login**//
    //**Begin Audity**//
    [JsonPropertyName("FeCre")] public string? FeCre { get; set; }
    [JsonPropertyName("FlSitReg")] public string? FlSitReg { get; set; }
    [JsonPropertyName("CoEstReg")] public int? CoEstReg { get; set; }

    [JsonPropertyName("CoEstReg")] public bool CoEstReg2 { get; set; }

    private string? _noEstReg;
    [JsonPropertyName("NoEstReg")]
    public string? NoEstReg
    {
        get
        {

            if (CoEstReg == 0)
            {
                if (CoMotivo != null)
                {
                    return _noEstReg + " - " + CoMotivo;
                }
                else
                {
                    return _noEstReg;
                }
            }
            else if (CoEstReg == 1)
            {
                return _noEstReg;
            }
            else
            {
                return _noEstReg;
            }

        }
        set
        {
            _noEstReg = value;
        }
    }

    [JsonPropertyName("CoMotivo")] public int? CoMotivo { get; set; }
    [JsonPropertyName("NoMotivo")] public string? NoMotivo { get; set; }
    [JsonPropertyName("CoVentaReemplazo")] public int? CoVentaReemplazo { get; set; }

    //**End Audity**//

    //**Begin State**//
    [BasicAttr][JsonPropertyName("CoEstadoPagina")] public int? CoEstadoPagina { get; set; }

    [JsonPropertyName("NoFuncion")] public string? NoFuncion { get; set; }
    [JsonPropertyName("NoInputSearch")] public string? NoInputSearch { get; set; }
    //**End State**//

    //**Others**//.
    [BasicAttr][JsonPropertyName("CoGrupo")] public int? CoGrupo { get; set; }
    [JsonPropertyName("NoTipoDocumento")] public string? NoTipoDocumento { get; set; }

    [JsonPropertyName("NoTipoDocumentoSigla")] public string? NoTipoDocumentoSigla { get; set; }

    [JsonPropertyName("NoPrefijoArchivo")] public string? NoPrefijoArchivo { get; set; }
    [JsonPropertyName("NoExtension")] public string? NoExtension { get; set; }
    [JsonPropertyName("NoArchivo")] public string? NoArchivo { get; set; }
    [JsonPropertyName("NoEmpresa")] public string? NoEmpresa { get; set; }
    [JsonPropertyName("NoEmpresaCorto")] public string? NoEmpresaCorto { get; set; }
    [JsonPropertyName("NoModulo")] public string? NoModulo { get; set; }

    [JsonPropertyName("NoCorreoElectronico")] public string? NoCorreoElectronico { get; set; }
    [JsonPropertyName("NoTelefonoFijo")] public string? NoTelefonoFijo { get; set; }
    [JsonPropertyName("NoTelefonoMovil")] public string? NoTelefonoMovil { get; set; }

    //**Begin Ubigeo**//
    [BasicAttr][JsonPropertyName("CoDepartamento")] public string? CoDepartamento { get; set; }

    [BasicAttr][JsonPropertyName("CoProvincia")] public string? CoProvincia { get; set; }

    [BasicAttr][JsonPropertyName("CoDistrito")] public string? CoDistrito { get; set; }

    [BasicAttr][JsonPropertyName("CoUbigeo")] public string? CoUbigeo { get; set; }

    [JsonPropertyName("NoDepartamento")] public string? NoDepartamento { get; set; }
    [JsonPropertyName("NoProvincia")] public string? NoProvincia { get; set; }
    [JsonPropertyName("NoDistrito")] public string? NoDistrito { get; set; }

    [JsonPropertyName("FeInicial")] public string? FeInicial { get; set; }
    [JsonPropertyName("FeFinal")] public string? FeFinal { get; set; }


    private int? _pageSize;
    [JsonPropertyName("PageSize")]
    public int? PageSize
    {
        get
        {
            if (_pageSize == null)
                return 10;
            return _pageSize;
        }
        set => _pageSize = value;
    }

    private int? _pageIndex;
    [JsonPropertyName("PageIndex")]
    public int? PageIndex
    {
        get
        {
            if (_pageIndex == null)
                return 0;
            return _pageIndex;
        }
        set => _pageIndex = value;
    }

    //[JsonPropertyName("PageSize")] public int? PageSize { get; set; }
    //[JsonPropertyName("PageIndex")] public int? PageIndex { get; set; }
    [JsonPropertyName("RowsCount")] public int? RowsCount { get; set; }
    //**End Paging**//


    //Begin: Parametros de la imagenes
    [JsonPropertyName("w")] public int? w { get; set; } // Scale
    [JsonPropertyName("h")] public int? h { get; set; } // Scale

    [JsonPropertyName("scale")] public int? scale { get; set; } // Scale
                                                                //End: Parametros de la imagenes
    [JsonPropertyName("TelCorLst")] public List<TelCorModel>? TelCorLst { get; set; }
    //public HtmlString? HtmlMenu { get; set; } // Scale

    [JsonPropertyName("FlFooter")] public int? FlFooter { get; set; } // Scale
    [JsonPropertyName("Id")] public int? Id { get; set; } // Scale
}

