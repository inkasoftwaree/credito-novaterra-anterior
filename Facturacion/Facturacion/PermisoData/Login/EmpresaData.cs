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
    public class EmpresaData : IDisposable
    {
        BaseData access;
        public EmpresaModel GetById(EmpresaModel c)
        {
            Parameter[] parm =
            {
            new("@CoEmpresa", c.CoEmpresa),
            new("@NoEmpresaCorto", c.NoEmpresaCorto),
            new("@NuDocumento", c.NuDocumento)
        };
            var i = access.ExecuteReader<EmpresaModel>(
                "USP_EMPRESA_SELBYID"
                , ref parm
            ).FirstOrDefault();
            return i;
        }


        public IEnumerable<EmpresaModel> GetAll(EmpresaModel c)
        {
            Parameter[] parm =
            {};

            var r = access.ExecuteReader<EmpresaModel>(
                "USP_EMPRESA_SELALL"
                , ref parm
            );
            return r;
        }

        public EmpresaData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Login);
        }
        public void Dispose() => access.Dispose();

    }
}