using Microsoft.AspNetCore.Html;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using static Mozo.Comun.Helper.Global.Glo;

namespace Mozo.Model;

[Serializable]
public class BaseModel
{

    //**End Ubigeo**//

    //**Begin Paging**//

    //GlobalSessionl User { get; set; }
    //**Begin Login**//

    [Key]
    [BasicAttr]
    [JsonPropertyName("CoEmpresa")]
    public int? CoEmpresa { get; set; }

    [JsonPropertyName("CoUsuarioLogin")] public int? CoUsuarioLogin { get; set; }

    //**End Login**//
    //**Begin Audity**//
    [JsonPropertyName("FeCre")] public string FeCre { get; set; }
    [JsonPropertyName("FlSitReg")] public string FlSitReg { get; set; }
    [JsonPropertyName("CoEstReg")] public int? CoEstReg { get; set; }

    [JsonPropertyName("NoEstReg")] public string NoEstReg { get; set; }
    //**End Audity**//

    //**Begin State**//
    [BasicAttr]
    [JsonPropertyName("CoEstadoPagina")]
    public int? CoEstadoPagina { get; set; }

    [JsonPropertyName("NoFuncion")] public string NoFuncion { get; set; }
    [JsonPropertyName("NoInputSearch")] public string NoInputSearch { get; set; }
    //**End State**//

    //**Others**//
    [JsonPropertyName("NoTipoDocumento")] public string NoTipoDocumento { get; set; }

    [JsonPropertyName("NoTipoDocumentoSigla")] public string NoTipoDocumentoSigla { get; set; }

    [JsonPropertyName("NoPrefijoArchivo")] public string NoPrefijoArchivo { get; set; }
    [JsonPropertyName("NoExtension")] public string NoExtension { get; set; }
    [JsonPropertyName("NoArchivo")] public string NoArchivo { get; set; }
    [JsonPropertyName("NoEmpresa")] public string NoEmpresa { get; set; }
    [JsonPropertyName("NoEmpresaCorto")] public string NoEmpresaCorto { get; set; }
    [JsonPropertyName("NoModulo")] public string NoModulo { get; set; }

    [JsonPropertyName("NoCorreoElectronico")] public string NoCorreoElectronico { get; set; }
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
    [JsonPropertyName("TelCorLst")] public List<TelCorModel> TelCorLst { get; set; }
    public HtmlString HtmlMenu { get; set; } // Scale
}

