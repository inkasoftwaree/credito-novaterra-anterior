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
    public partial class LoteData : IDisposable
    {
        BaseData access;
        public IEnumerable<LoteModel> GetAll(LoteModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoProyecto", c.CoProyecto ),
                new Parameter("@CoEtapa", c.CoEtapa ),
                new Parameter("@CoManzana", c.CoManzana ),
                new Parameter("@CoEtapaCosto", c.CoEtapaCosto )
                };
            var result = access.ExecuteReader<LoteModel>(
            "USP_LOTE_RPT_SELALL"
            , ref parm
            );
            return result;
        }





        public LoteData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Urbano);
        }
        public void Dispose() => access.Dispose();
    }
}