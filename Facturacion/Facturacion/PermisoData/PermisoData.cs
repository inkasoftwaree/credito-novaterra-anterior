using Mozo.Comun.Data;
using Mozo.Comun.Helper.Enu;
using Mozo.Model.Maestro;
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

public partial class PermisoData : IDisposable
{
    BaseData access;
    public PermisoData()
    {
        access = new BaseData(EnuCommon.Bd.Schema.Seguridad);
    }
    public void Dispose() => access.Dispose();

    public int Insert(PermisoModel c)
    {
        Parameter[] parm =
        {
             new("@CoEmpresa", c.CoEmpresa),
            new("@CoPermiso", c.CoPermiso),
            new("@CoPersona", c.CoPersona),
            new("@NoUsuario", c.NoUsuario),
            new("@NoClave", c.NoClave),
            new("@CoUsuCre", c.CoUsuarioLogin)
        };

        var result = access.ExecuteScalar<int>(
            "USP_PERMISO_INSERT"
            , ref parm
        );
        return result;
    }

    public int Update(PermisoModel c)
    {
        Parameter[] parm =
        {
              new("@CoEmpresa", c.CoEmpresa),
            new("@CoPermiso", c.CoPermiso),
            new("@CoPersona", c.CoPersona),
            new("@NoUsuario", c.NoUsuario),
            new("@NoClave", c.NoClave),
            new("@CoUsuCre", c.CoUsuarioLogin)
        };


        var result = access.ExecuteScalar<int>(
            "USP_PERMISO_UPDATE"
            , ref parm
        );
        return result;
    }

    public int UpdatePassword(PermisoModel c)
    {
        Parameter[] parm =
        {
            new("@CoPermiso", c.CoPermiso),
            new("@NoClaveNuevo", c.NoClave),
            new("@CoUsuMod", c.CoUsuarioLogin)
        };


        var result = access.ExecuteScalar<int>(
            "USP_PERMISO_UPDATEPASSWORD"
            , ref parm
        );
        return result;
    }

    public int UpdateState(PermisoModel c)
    {
        Parameter[] parm =
        {
            new("@CoEmpresa", c.CoEmpresa),
            new("@CoPermiso", c.CoPermiso),
            new("@CoEstReg", c.CoEstReg),
            new("@CoUsuMod", c.CoUsuarioLogin)
        };


        var result = access.ExecuteScalar<int>(
            "USP_PERMISO_UPDATESTATE"
            , ref parm
        );
        return result;
    }


    public IEnumerable<PersonaModel> GetAllActivo(PermisoModel c)
    {
        Parameter[] parm =
        {
            new("@CoEmpresa", c.CoEmpresa)
        };
        var r = access.ExecuteReader<PersonaModel>(
            "USP_PERMISO_SELALLACTIVO"
            , ref parm
        );
        return r;
    }

    public PersonaModel GetById(PermisoModel c)
    {
        Parameter[] parm =
        {
            new("@CoPersona", c.CoPersona)
        };


        var i = access.ExecuteReader<PersonaModel>(
            "USP_PERMISO_SELBYID"
            , ref parm
        ).FirstOrDefault();
        return i;
    }

    public IEnumerable<PersonaModel> GetAll(PermisoModel c)
    {
        Parameter[] parm =
        {   new("@CoEmpresa", c.Filter.CoEmpresa),
            new("@PageSize", c.Filter.PageSize),
            new("@PageIndex", c.Filter.PageIndex),
            new("@NoInputSearch", c.Filter.NoInputSearch)
        };

        var r = access.ExecuteReader<PersonaModel>(
            "USP_PERMISO_SELALL"
            , ref parm
        );
        return r;
    }
}