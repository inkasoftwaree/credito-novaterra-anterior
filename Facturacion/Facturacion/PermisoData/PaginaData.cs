using Mozo.Comun.Data;
using Mozo.Comun.Helper.Enu;
using Mozo.Model.Seguridad;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	14/11/2022	Created
///</history>
namespace Mozo.SeguridadData;

public partial class PaginaData : IDisposable
{
    BaseData access;
    public PaginaData()
    {
        access = new BaseData(EnuCommon.Bd.Schema.Seguridad);
    }
    public void Dispose() => access.Dispose();

    public int Insert(PaginaModel c)
    {
        Parameter[] parm =
        {
            new("@CoPagina", c.CoPagina),
            new("@CoModulo", c.CoModulo),
            new("@CoArea", c.CoArea),
            new("@CoMenu", c.CoMenu),
            new("@CoPaginaPadre", c.CoPaginaPadre),
            new("@NoOpcion", c.NoOpcion),
            new("@NuOrden", c.NuOrden),
            new("@CoTipoPagina", c.CoTipoPagina),
            new("@TxDescripcion", c.TxDescripcion),
            new("@NoParametro", c.NoParametro),
            new("@NoControlador", c.NoControlador),
            new("@NoAccion", c.NoAccion),
            new("@CoUsuCre", c.CoUsuarioLogin)
        };
        var result = access.ExecuteScalar<int>(
            "PAGINA_ADD"
            , ref parm
        );
        return result;
    }

    public int Update(PaginaModel c)
    {
        Parameter[] parm =
        {
            new("@CoModulo", c.CoModulo),
            new("@CoArea", c.CoArea),
            new("@CoPagina", c.CoPagina),
            new("@CoMenu", c.CoMenu),
            new("@CoPaginaPadre", c.CoPaginaPadre),
            new("@NoOpcion", c.NoOpcion),
            new("@NuOrden", c.NuOrden),
            new("@CoTipoPagina", c.CoTipoPagina),
            new("@TxDescripcion", c.TxDescripcion),
            new("@NoParametro", c.NoParametro),
            new("@NoControlador", c.NoControlador),
            new("@NoAccion", c.NoAccion),
              new("@CoEstReg", c.CoEstReg),
            new("@CoUsuMod", c.CoUsuarioLogin)
        };

        var result = access.ExecuteScalar<int>(
            "PAGINA_EDIT"
            , ref parm
        );
        return result;
    }

    public int UpdateState(PaginaModel c)
    {
        Parameter[] parm =
        {
            new("@CoModulo", c.CoModulo),
            new("@CoPagina", c.CoPagina),
            new("@CoEstReg", c.CoEstReg),
            new("@CoUsuMod", c.CoUsuarioLogin)
        };


        var result = access.ExecuteScalar<int>(
            "PAGINA_EDIT_EST"
            , ref parm
        );
        return result;
    }

    public int Delete(PaginaModel c)
    {
        Parameter[] parm =
        {
            new("@CoModulo", c.CoModulo),
            new("@CoPagina", c.CoPagina),
            new("@CoUsuEli", c.CoUsuarioLogin)
        };

        var result = access.ExecuteScalar<int>(
            "PAGINA_DEL"
            , ref parm
        );
        return result;
    }


    public PaginaModel GetById(PaginaModel c)
    {
        Parameter[] parm =
        {
            new("@CoModulo", c.CoModulo),
            new("@CoPagina", c.CoPagina)
        };

        var i = access.ExecuteReader<PaginaModel>(
            "USP_PAGINA_SELBYID"
            , ref parm
        ).FirstOrDefault();
        return i;
    }


    public IEnumerable<PaginaModel> GetAllPagina(PaginaModel c)
    {
        Parameter[] parm =
        {
            new("@CoModulo", c.CoModulo),
            new("@CoTipoPagina", 1)
        };
        var r = access.ExecuteReader<PaginaModel>(
            "USP_PAGINA_SELALL"
            , ref parm
        );
        return r;
    }

    public IEnumerable<SubPaginaModel> GetAllSubPagina(SubPaginaModel c)
    {
        Parameter[] parm =
        {
            new("@CoModulo", c.CoModulo),
            new("@CoTipoPagina", 2)
        };

        var r = access.ExecuteReader<SubPaginaModel>(
            "USP_PAGINA_SELALL"
            , ref parm
        );
        return r;
    }

    public IEnumerable<PaginaFlotanteModel> GetAllPaginaFlotante(PaginaFlotanteModel c)
    {
        Parameter[] parm =
        {
            new("@CoModulo", c.CoModulo),
            new("@CoTipoPagina", 3)
        };
        var r = access.ExecuteReader<PaginaFlotanteModel>(
            "USP_PAGINA_SELALL"
            , ref parm
        );
        return r;
    }


    public IEnumerable<ServicioWebModel> GetAllServicioWeb(ServicioWebModel c)
    {
        Parameter[] parm =
        {
            new("@CoModulo", c.CoModulo),
            new("@CoTipoPagina", 4)
        };

        var r = access.ExecuteReader<ServicioWebModel>(
            "USP_PAGINA_SELALL"
            , ref parm
        );
        return r;
    }


    public IEnumerable<PaginaModel> GetAllPaginaActivo(PaginaModel c)
    {
        Parameter[] parm =
        {
            new("@CoModulo", c.CoModulo),
            new("@CoTipoPagina", 1)
        };

        var r = access.ExecuteReader<PaginaModel>(
            "USP_PAGINA_SELALLACTIVO"
            , ref parm
        );
        return r;
    }

    public IEnumerable<SubPaginaModel> GetAllSubPaginaActivo(SubPaginaModel c)
    {
        Parameter[] parm =
        {
            new("@CoModulo", c.CoModulo),
            new("@CoTipoPagina", 2)
        };

        var r = access.ExecuteReader<SubPaginaModel>(
            "USP_PAGINA_SELALLACTIVO"
            , ref parm
        );
        return r;
    }

    public IEnumerable<PaginaFlotanteModel> GetAllPaginaFlotanteActivo(PaginaFlotanteModel c)
    {
        Parameter[] parm =
        {
            new("@CoModulo", c.CoModulo),
            new("@CoTipoPagina", 3)
        };

        var r = access.ExecuteReader<PaginaFlotanteModel>(
            "USP_PAGINA_SELALLACTIVO"
            , ref parm
        );
        return r;
    }


    public IEnumerable<ServicioWebModel> GetAllServicioWebActivo(ServicioWebModel c)
    {
        Parameter[] parm =
        {
            new("@CoModulo", c.CoModulo),
            new("@CoTipoPagina", 4)
        };

        var r = access.ExecuteReader<ServicioWebModel>(
            "USP_PAGINA_SELALLACTIVO"
            , ref parm
        );
        return r;
    }
}