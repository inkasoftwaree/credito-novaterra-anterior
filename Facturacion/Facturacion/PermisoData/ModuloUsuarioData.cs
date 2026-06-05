using Mozo.Comun.Data;
using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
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

public partial class ModuloUsuarioData : IDisposable
{
    BaseData access;
    public ModuloUsuarioData()
    {
        access = new BaseData(EnuCommon.Bd.Schema.Seguridad);
    }
    public void Dispose() => access.Dispose();

    public int Insert(ModuloUsuarioModel c)
    {
        Parameter[] parm =
        {
            new("@CoEmpresa", c.CoEmpresa),
            new("@CoModuloUsuario", c.CoModuloUsuario),
            new("@CoModulo", c.CoModulo),
            new("@CoPersona", c.CoPersona),
            new("@CoPerfil", c.CoPerfil),
            new("@FeExpiracion", c.FeExpiracion.FechaBd())
        };
        var result = access.ExecuteScalar<int>(
            "USP_MODULOUSUARIO_INSERT"
            , ref parm
        );
        return result;
    }

    public int Update(ModuloUsuarioModel c)
    {
        Parameter[] parm =
        {
            new("@CoEmpresa", c.CoEmpresa),
            new("@CoModuloUsuario", c.CoModuloUsuario),
            new("@CoModulo", c.CoModulo),
            new("@CoPersona", c.CoPersona),
            new("@CoPerfil", c.CoPerfil),
            new("@FeExpiracion", c.FeExpiracion.FechaBd())
        };

        var result = access.ExecuteScalar<int>(
            "USP_MODULOUSUARIO_UPDATE"
            , ref parm
        );
        return result;
    }

    public int UpdateConfiguracion(ModuloUsuarioModel c)
    {
        Parameter[] parm =
        {
            new("@CoEmpresa", c.CoEmpresa),
            new("@CoModuloUsuario", c.CoModuloUsuario),
            new("@TxConfiguracion", c.TxConfiguracion)
        };


        var result = access.ExecuteScalar<int>(
            "USP_MODULOUSUARIO_UPDATECONFIGURACION"
            , ref parm
        );
        return result;
    }

    public int Delete(ModuloUsuarioModel c)
    {
        Parameter[] parm =
        {
            new("@CoEmpresa", c.CoEmpresa),
            new("@CoModuloUsuario", c.CoModuloUsuario)
        };

        var result = access.ExecuteScalar<int>(
            "USP_MODULOUSUARIO_DELETE"
            , ref parm
        );
        return result;
    }

    public IEnumerable<ModuloUsuarioModel> GetAllModulo(ModuloUsuarioModel c)
    {
        Parameter[] parm =
        {
            new("@CoEmpresa", c.CoEmpresa),
            new("@CoModulo", c.CoModulo)
        };
        var r = access.ExecuteReader<ModuloUsuarioModel>(
            "USP_MODULOUSUARIO_SELALLMODULO"
            , ref parm
        );
        return r;
    }

    public IEnumerable<ModuloUsuarioModel> GetAllPersona(ModuloUsuarioModel c)
    {
        Parameter[] parm =
        {
            new("@CoEmpresa", c.CoEmpresa),
            new("@CoPersona", c.CoPersona)
        };
        var r = access.ExecuteReader<ModuloUsuarioModel>(
            "USP_MODULOUSUARIO_SELALLPERSONA"
            , ref parm
        );
        return r;
    }

    public ModuloUsuarioModel GetById(ModuloUsuarioModel c)
    {
        Parameter[] parm =
        {
            new("@CoEmpresa", c.CoEmpresa),
            new("@CoModuloUsuario", c.CoModuloUsuario)
        };

        var r = access.ExecuteReader<ModuloUsuarioModel>(
            "USP_MODULOUSUARIO_SELBYID"
            , ref parm
        ).FirstOrDefault();
        return r;
    }

    public ModuloUsuarioModel SelByModuloAndPersona(ModuloUsuarioModel c)
    {
        Parameter[] parm =
        {
            new("@CoEmpresa", c.CoEmpresa),
            new("@CoModulo", c.CoModulo),
            new("@CoPersona", c.CoPersona)
        };

        var r = access.ExecuteReader<ModuloUsuarioModel>(
            "USP_MODULOUSUARIO_SelByModuloAndPersona"
            , ref parm
        ).FirstOrDefault();
        return r;
    }

    //SelByModuloAndPersona
}