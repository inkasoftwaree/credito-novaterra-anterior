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
    public partial class CuotaData : IDisposable
    {
        BaseData access;


        public IEnumerable<CuotaModel>? GetAllByCuotaProceso(CuotaModel? c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoCuotaProceso", c.CoCuotaProceso)
            };
            var result = access.ExecuteReader<CuotaModel>(
            "USP_CUOTA_RPT_ALLBYCUOTAPROCESO"
            , ref parm
            );
            return result;
        }

        public IEnumerable<CuotaModel> GetAll(CuotaModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoCredito", c.CoCredito),
                new Parameter("@CoEstReg", c.CoEstReg)
            };
            var result = access.ExecuteReader<CuotaModel>(
            "USP_CUOTA_RPT_ALL"
            , ref parm
            );
            return result;
        }


        public IEnumerable<CuotaModel> DocPagoGetAll(CuotaModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoCredito", c.CoCredito),
                new Parameter("@CoEstReg", c.CoEstReg)
            };
            var result = access.ExecuteReader<CuotaModel>(
            "USP_CUOTA_RPT_DOCPAGOALL"
            , ref parm
            );
            return result;
        }

        public IEnumerable<CuotaModel> VentaGetAll(CuotaModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoCredito", c.CoCredito),
                new Parameter("@CoEstReg", c.CoEstReg)
            };
            var result = access.ExecuteReader<CuotaModel>(
            "USP_CUOTA_RPT_VENTAALL"
            , ref parm
            );
            return result;
        }

        public CuotaData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Urbano);
        }
        public void Dispose() => access.Dispose();



    }
}