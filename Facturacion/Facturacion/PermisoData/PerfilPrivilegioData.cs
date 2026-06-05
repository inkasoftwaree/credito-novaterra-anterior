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
public partial class PerfilPrivilegioData : IDisposable
{
    BaseData access;
    public PerfilPrivilegioData()
    {
        access = new BaseData(EnuCommon.Bd.Schema.Seguridad);
    }
    public void Dispose() => access.Dispose();

    public int Insert(PerfilPrivilegioModel c)
    {
        Parameter[] parm =
        {
            new("@CoModulo", c.CoModulo),
            new("@CoMenu", c.CoMenu),
            new("@CoPerfil", c.CoPerfil),
            new("@CoPagina", c.CoPagina),
            new("@CoPaginaPadre", c.CoPaginaPadre),
            new("@CoUsuCre", c.CoUsuarioLogin)
        };

        var result = access.ExecuteScalar<int>(
            "PERFIL_PRIVILEGIO_ADD"
            , ref parm
        );
        return result;
    }

    public int Delete(PerfilPrivilegioModel c)
    {
        Parameter[] parm =
        {
            new("@CoModulo", c.CoModulo),
            new("@CoPerfil", c.CoPerfil)
        };

        var result = access.ExecuteScalar<int>(
            "PERFIL_PRIVILEGIO_DEL"
            , ref parm
        );
        return result;
    }


    public IEnumerable<PerfilPrivilegioModel> GetAll(PerfilPrivilegioModel c)
    {
        Parameter[] parm =
        {
            new("@CoModulo", c.CoModulo),
            new("@CoPerfil", c.CoPerfil)
        };


        var r = access.ExecuteReader<PerfilPrivilegioModel>(
            "PERFIL_PRIVILEGIO_LST"
            , ref parm
        );
        return r;
    }
}