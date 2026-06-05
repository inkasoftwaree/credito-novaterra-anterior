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
    public class RedirectData : IDisposable
    {
        BaseData access;
        public int Insert(RedirectModel c)
        {
            Parameter[] parm =
            {
            new("@CoEmpresa", c.CoEmpresa),
            new("@CoRedirect", c.CoRedirect),
            new("@CoPermiso", c.CoPermiso),
            new("@CoPersona", c.CoPersona),
            new("@CoModulo", c.CoModulo),
            new("@FeRedirect", c.FeRedirect)
        };

            var result = access.ExecuteScalar<int>(
                "USP_REDIRECT_INSERT"
                , ref parm
            );
            return result;
        }

        public int Delete(RedirectModel c)
        {
            Parameter[] parm =
            {
            new("@CoEmpresa", c.CoEmpresa),
            new("@CoRedirect", c.CoRedirect)
        };


            var result = access.ExecuteScalar<int>(
                "USP_REDIRECT_DELETEBYID"
                , ref parm
            );
            return result;
        }


        public RedirectModel GetById(RedirectModel c)
        {
            Parameter[] parm =
            {
            new("@CoEmpresa", c.CoEmpresa),
            new("@CoRedirect", c.CoRedirect)
        };


            var i = access.ExecuteReader<RedirectModel>(
                "USP_REDIRECT_SELBYID"
                , ref parm
            ).FirstOrDefault();
            return i;
        }

        public RedirectData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Login);
        }
        public void Dispose() => access.Dispose();

    }

}