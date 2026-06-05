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

public partial class PerfilData : IDisposable
{
    BaseData access;
    public PerfilData()
    {
        access = new BaseData(EnuCommon.Bd.Schema.Seguridad);
    }
    public void Dispose() => access.Dispose();

    public int Insert(PerfilModel c)
    {
        Parameter[] parm =
        {
            new("@CoPerfil", c.CoPerfil),
            new("@CoModulo", c.CoModulo),
            new("@NoPerfil", c.NoPerfil),
            new("@FlDefault", c.FlDefault),
            new("@CoUsuCre", c.CoUsuarioLogin)
        };

        var result = access.ExecuteScalar<int>(
            "USP_PERFIL_INSERT"
            , ref parm
        );
        return result;
    }

    public int Update(PerfilModel c)
    {
        Parameter[] parm =
        {
            new("@CoModulo", c.CoModulo),
            new("@CoPerfil", c.CoPerfil),
            new("@NoPerfil", c.NoPerfil),
             new("@FlDefault", c.FlDefault),
            new("@CoUsuMod", c.CoUsuarioLogin)
        };


        var result = access.ExecuteScalar<int>(
            "USP_PERFIL_UPDATE"
            , ref parm
        );
        return result;
    }

    public int UpdateState(PerfilModel c)
    {
        Parameter[] parm =
        {
            new("@CoModulo", c.CoModulo),
            new("@CoPerfil", c.CoPerfil),
            new("@CoEstReg", c.CoEstReg),
            new("@CoUsuMod", c.CoUsuarioLogin)
        };


        var result = access.ExecuteScalar<int>(
            "PERFIL_EDIT_EST"
            , ref parm
        );
        return result;
    }

    public int Delete(PerfilModel c)
    {
        Parameter[] parm =
        {
            new("@CoModulo", c.CoModulo),
            new("@CoPerfil", c.CoPerfil),
            new("@CoUsuEli", c.CoUsuarioLogin)
        };


        var result = access.ExecuteScalar<int>(
            "PERFIL_DEL"
            , ref parm
        );
        return result;
    }

    public int SetDefault(PerfilModel c)
    {
        Parameter[] parm =
        {
            new("@CoModulo", c.CoModulo),
            new("@CoPerfil", c.CoPerfil),
             new("@FlDefault", c.FlDefault),
            new("@CoUsuMod", c.CoUsuarioLogin)
        };


        var result = access.ExecuteScalar<int>(
            "USP_PERFIL_SETDEFAULT"
            , ref parm
        );
        return result;
    }

    public IEnumerable<PerfilModel> GetAll(PerfilModel c)
    {
        Parameter[] parm =
        {
            new("@CoModulo", c.CoModulo)
        };


        var r = access.ExecuteReader<PerfilModel>(
            "USP_PERFIL_SELALL"
            , ref parm
        );
        return r;
    }

    public IEnumerable<PerfilModel> GetAllActivo(PerfilModel c)
    {
        Parameter[] parm =
        {
            new("@CoModulo", c.CoModulo)
        };


        var r = access.ExecuteReader<PerfilModel>(
            "USP_PERFIL_SELALLACTIVO"
            , ref parm
        );
        return r;
    }

    public PerfilModel GetById(PerfilModel c)
    {
        Parameter[] parm =
        {
            new("@CoModulo", c.CoModulo),
            new("@CoPerfil", c.CoPerfil)
        };


        var i = access.ExecuteReader<PerfilModel>(
            "USP_PERFIL_SELBYID"
            , ref parm
        ).FirstOrDefault();
        return i;
    }


    public PerfilModel GetDefault(PerfilModel c)
    {
        Parameter[] parm =
        {
            new("@CoModulo", c.CoModulo)
        };
        var i = access.ExecuteReader<PerfilModel>(
            "USP_PERFIL_GETDEFAULT"
            , ref parm
        ).FirstOrDefault();
        return i;
    }
}