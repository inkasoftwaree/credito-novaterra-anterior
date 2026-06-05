using Mozo.Comun.Data;
using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.Model.Urbano;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	05/02/2022	Created
///</history>
namespace Mozo.CreditoData
{
    public partial class CuotaProcesoData : IDisposable
    {
        BaseData access;
        public int Insert(CuotaProcesoModel? c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoCredito", c.CoCredito ),
                new Parameter("@CoCuotaProceso", c.CoCuotaProceso ),

                new Parameter("@SsFinanciamiento", c.SsFinanciamiento ),


                new Parameter("@FePrimeraCuota", c.FePrimeraCuota.FechaBd() ),
                new Parameter("@QtPeriodo", c.QtPeriodo ),
                new Parameter("@PqInteresAnual", c.PqInteresAnual ),
                new Parameter("@PqInteresMensual", c.PqInteresMensual ),
                new Parameter("@SsMontoCuota", c.SsMontoCuota ),
                new Parameter("@CoUsuCre", c.CoUsuarioLogin )
            };
            var result = access.ExecuteScalar<int>(
            "USP_CUOTAPROCESO_INSERT"
            , ref parm
            );
            return result;
        }

        public int Update(CuotaProcesoModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoCredito", c.CoCredito ),
                new Parameter("@CoCuotaProceso", c.CoCuotaProceso ),

                new Parameter("@SsFinanciamiento", c.SsFinanciamiento ),

                new Parameter("@FePrimeraCuota", c.FePrimeraCuota.FechaBd() ),
                new Parameter("@QtPeriodo", c.QtPeriodo ),
                new Parameter("@PqInteresAnual", c.PqInteresAnual ),
                new Parameter("@PqInteresMensual", c.PqInteresMensual ),
                new Parameter("@SsMontoCuota", c.SsMontoCuota ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };
            var result = access.ExecuteScalar<int>(
            "USP_CUOTAPROCESO_UPDATE"
            , ref parm
            );
            return result;
        }

        public int Delete(CuotaProcesoModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoCuotaProceso", c.CoCuotaProceso ),
                new Parameter("@CoUsuEli", c.CoUsuarioLogin)
        };
            var result = access.ExecuteScalar<int>(
            "USP_CUOTAPROCESO_DELETEBYID"
            , ref parm
            );
            return result;
        }

        public IEnumerable<CuotaProcesoModel> GetAll(CuotaProcesoModel c)
        {
            var parm = new Parameter[] {
             new Parameter("@CoEmpresa", c.CoEmpresa ),
              new Parameter("@CoCredito", c.CoCredito )
            };
            var result = access.ExecuteReader<CuotaProcesoModel>(
            "USP_CUOTAPROCESO_SELALL"
            , ref parm
            );
            return result;
        }

        public CuotaProcesoModel GetById(CuotaProcesoModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c?.CoEmpresa ),
                new Parameter("@CoCuotaProceso", c.CoCuotaProceso )
            };
            try
            {
                var result = access.ExecuteReader<CuotaProcesoModel>(
                "USP_CUOTAPROCESO_SELBYID"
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