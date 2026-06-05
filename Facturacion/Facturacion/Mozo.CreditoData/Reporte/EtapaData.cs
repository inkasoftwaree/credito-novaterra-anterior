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
    public partial class EtapaData : IDisposable
    {
        BaseData access;

        public EtapaModel? GetById(EtapaModel? c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoEtapa", c.CoEtapa ),
                };
            try
            {
                var result = access.ExecuteReader<EtapaModel>(
                "USP_ETAPA_RPT_SELBYID"
                , ref parm
                ).FirstOrDefault();
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public EtapaData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Urbano);
        }
        public void Dispose() => access.Dispose();

    }
}