using Mozo.Comun.Data;
using Mozo.Comun.Helper.Enu;
using Mozo.Model.Urbano;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	05/02/2022	Created
///</history>
namespace Mozo.CreditoData.Reporte
{
    public partial class CuotaProcesoData : IDisposable
    {
        BaseData access;

        public CuotaProcesoModel? GetById(CuotaProcesoModel? c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c?.CoEmpresa ),
                  new Parameter("@CoCuotaProceso", c.CoCuotaProceso )
                };
            try
            {
                var result = access.ExecuteReader<CuotaProcesoModel>(
                "USP_CUOTAPROCESO_RPTBYID"
                , ref parm
                ).FirstOrDefault();
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public CuotaProcesoData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Urbano);
        }
        public void Dispose() => access.Dispose();

    }
}