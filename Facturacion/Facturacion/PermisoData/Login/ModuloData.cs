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
    public class ModuloData : IDisposable
    {
        BaseData access;
        public IEnumerable<ModuloModel> GetAll()
        {
            Parameter[] parm =
            {
        };

            var r = access.ExecuteReader<ModuloModel>(
                "USP_MODULO_SELALL"
                , ref parm
            );
            return r;
        }

        public ModuloModel GetById(ModuloModel c)
        {
            Parameter[] parm =
            {
            new("@CoModulo", c.CoModulo)
        };


            ModuloModel i = access.ExecuteReader<ModuloModel>(
                "USP_MODULO_SELBYID"
                , ref parm
            ).FirstOrDefault();
            return i;
        }

        public ModuloData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Login);
        }
        public void Dispose() => access.Dispose();

    }
}