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

public partial class MenuData : IDisposable
{
    BaseData access;
    public MenuData()
    {
        access = new BaseData(EnuCommon.Bd.Schema.Seguridad);
    }
    public void Dispose() => access.Dispose();
    public int Insert(MenuModel c)
    {
        Parameter[] parm =
        {
            new("@CoMenu", c.CoMenu),
            new("@CoModulo", c.CoModulo),
            new("@NuOrden", c.NuOrden),
            new("@NoMenu", c.NoMenu),
            new("@CoUsuCre", c.CoUsuarioLogin)
        };


        var result = access.ExecuteScalar<int>(
            "MENU_ADD"
            , ref parm
        );
        return result;
    }

    public int Update(MenuModel c)
    {
        Parameter[] parm =
        {
            new("@CoMenu", c.CoMenu),
            new("@CoModulo", c.CoModulo),
            new("@NuOrden", c.NuOrden),
            new("@NoMenu", c.NoMenu),
              new("@CoEstReg", c.CoEstReg),
            new("@CoUsuMod", c.CoUsuarioLogin)
        };


        var result = access.ExecuteScalar<int>(
            "MENU_EDIT"
            , ref parm
        );
        return result;
    }

    public int UpdateState(MenuModel c)
    {
        Parameter[] parm =
        {
            new("@CoModulo", c.CoModulo),
            new("@CoMenu", c.CoMenu),
            new("@CoEstReg", c.CoEstReg),
            new("@CoUsuMod", c.CoUsuarioLogin)
        };


        var result = access.ExecuteScalar<int>(
            "MENU_EDIT_EST"
            , ref parm
        );
        return result;
    }

    public int Delete(MenuModel c)
    {
        Parameter[] parm =
        {
            new("@CoModulo", c.CoModulo),
            new("@CoMenu", c.CoMenu),
            new("@CoUsuEli", c.CoUsuarioLogin)
        };


        var result = access.ExecuteScalar<int>(
            "MENU_DEL"
            , ref parm
        );
        return result;
    }

    public IEnumerable<MenuModel> GetAll(MenuModel c)
    {
        Parameter[] parm =
        {
            new("@CoModulo", c.CoModulo)
        };


        var r = access.ExecuteReader<MenuModel>(
            "MenuGets"
            , ref parm
        );
        return r;
    }

    public IEnumerable<MenuModel> GetAllActivo(MenuModel c)
    {
        Parameter[] parm =
        {
            new("@CoModulo", c.CoModulo)
        };


        var r = access.ExecuteReader<MenuModel>(
            "MenuGetsActivo"
            , ref parm
        );
        return r;
    }

    public MenuModel GetById(MenuModel c)
    {
        Parameter[] parm =
        {
            new("@CoModulo", c.CoModulo),
            new("@CoMenu", c.CoMenu)
        };

        var r = access.ExecuteReader<MenuModel>(
            "MENU_ID"
            , ref parm
        ).FirstOrDefault();
        return r;
    }
}