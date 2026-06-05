using Mozo.Comun.Data;
using Mozo.Comun.Helper.Enu;
using Mozo.Model.Maestro;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	14/11/2022	Created
///</history>
namespace Mozo.MaestroData.Reporte
{
    public class TipoData : IDisposable
    {
        BaseData access;
        public IEnumerable<TipoModel> GetAll(TipoModel c)
        {
            Parameter[] parm =  {
                 new ("@CoEmpresa", c.Filter.CoEmpresa),
                 new ("@CoGrupo", c.Filter.CoGrupo),
                 new ("@NoInputSearch", c.Filter.NoInputSearch),
                 new ("@CoEstReg", c.Filter.CoEstReg)
            };
            IEnumerable<TipoModel> r = access.ExecuteReader<TipoModel>(
            "USP_TIPO_RPTALL"
            , ref parm
            );
            return r;
        }

        public TipoData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Maestro);
        }
        public void Dispose() => access.Dispose();
    }
}