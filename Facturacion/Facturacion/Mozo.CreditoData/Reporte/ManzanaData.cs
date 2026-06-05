using Mozo.Comun.Data;
using Mozo.Comun.Helper.Enu;
using Mozo.Model.Urbano;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	21/12/2021	Created
///</history>
namespace Mozo.CreditoData.Reporte
{
    public partial class ManzanaData : IDisposable
    {

        BaseData access;
        public IEnumerable<ManzanaModel> GetAll(ManzanaModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoEtapa", c.CoEtapa )
            };
            var result = access.ExecuteReader<ManzanaModel>("USP_MANZANA_RPT_SELALL", ref parm);
            return result;
        }

        public ManzanaData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Urbano);
        }
        public void Dispose() => access.Dispose();

    }
}