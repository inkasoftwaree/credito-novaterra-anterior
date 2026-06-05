using Mozo.Comun.Data;
using Mozo.Comun.Helper.Enu;
using Mozo.Model.Urbano;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	16/11/2021	Created
///</history>
namespace Mozo.CreditoData.Reporte
{

    public partial class ComisionData : IDisposable
    {
        BaseData access;

        public IEnumerable<ComisionModel> GetAll(ComisionModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoCredito", c.CoCredito )
            };
            var result = access.ExecuteReader<ComisionModel>(
            "USP_COMISION_RPTALL"
            , ref parm
            );
            return result;
        }





        public ComisionData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Urbano);
        }
        public void Dispose() => access.Dispose();
    }
}