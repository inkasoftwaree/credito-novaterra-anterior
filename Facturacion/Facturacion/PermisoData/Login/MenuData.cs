using Mozo.Comun.Data;
using Mozo.Comun.Helper.Enu;
using Mozo.Model.Seguridad;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	16/11/2018	Created
///</history>
namespace Mozo.SeguridadData.Login
{
    public class MenuData : IDisposable
    {
        BaseData access;
        public IEnumerable<MenuModel> GetAll(MenuModel c)
        {
            Parameter[] parm =
            {
            new("@CoEmpresa", c.CoEmpresa),
            new("@CoModulo", c.CoModulo),
            new("@CoPersona", c.CoPersona)
        };


            var r = access.ExecuteReader<MenuModel>(
                "USP_MENU_SELALL"
                , ref parm
            );
            return r;
        }


        public MenuData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Login);
        }
        public void Dispose() => access.Dispose();

    }
}