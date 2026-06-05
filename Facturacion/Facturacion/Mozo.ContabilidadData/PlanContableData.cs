using Mozo.Comun.Data;
using Mozo.Comun.Helper.Enu;
using Mozo.Model.Contabilidad;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	14/11/2022	Created
///</history>
namespace Mozo.ContabilidadData
{
    public class PlanContableData : IDisposable
    {
        BaseData access;
        public int Insert(PlanContableModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoPlanContable", c.CoPlanContable ),
                new Parameter("@CoElemento", c.CoElemento ),
                new Parameter("@CoCuenta", c.CoCuenta ),
                new Parameter("@NoCuenta", c.NoCuenta ),
                new Parameter("@CoTipoCuenta", c.CoTipoCuenta ),
                new Parameter("@CoUsuCre", c.CoUsuarioLogin )
            };
            try
            {
                var result = access.ExecuteScalar<int>(
                "USP_PLANCONTABLE_INSERT"
                , ref parm
                );
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int Update(PlanContableModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoPlanContable", c.CoPlanContable ),
                new Parameter("@CoElemento", c.CoElemento ),
                new Parameter("@CoCuenta", c.CoCuenta ),
                new Parameter("@NoCuenta", c.NoCuenta ),
                new Parameter("@CoTipoCuenta", c.CoTipoCuenta ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };
            try
            {
                var result = access.ExecuteScalar<int>(
                "USP_PLANCONTABLE_UPDATE"
                , ref parm
                );
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int UpdateState(PlanContableModel c)
        {
            Parameter[] parm = new[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoPlanContable", c.CoPlanContable),
                new Parameter("@CoEstReg", c.CoEstReg),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin)
            };
            var result = access.ExecuteScalar<int>(
                    "USP_PLANCONTABLE_UPDATESTATE", ref parm
            );
            return result;
        }
        public int Delete(PlanContableModel c)
        {
            Parameter[] parm = new[] {
                new Parameter("@CoPlanContable", c.CoPlanContable ),
                new Parameter("@CoUsuEli", c.CoUsuarioLogin)
            };
            try
            {
                var result = access.ExecuteScalar<int>(
                "USP_PLANCONTABLE_DELETEBYID"
                , ref parm
                );
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public IEnumerable<PlanContableModel> GetAll(PlanContableModel c)
        {
            Parameter[] parm = new[] {
                 new Parameter("@PageSize", c.PageSize),
                new Parameter("@PageIndex", c.PageIndex),
                new Parameter("@CoElemento", c.CoElemento),
                new Parameter("@CoTipoCuenta", c.CoTipoCuenta)
            };
            try
            {
                var result = access.ExecuteReader<PlanContableModel>(
                "USP_PLANCONTABLE_SELALL"
                , ref parm
                );
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public IEnumerable<PlanContableModel> GetAllActive(PlanContableModel c)
        {
            Parameter[] parm = new[] {
                new Parameter("@CoElemento", c.CoElemento),
                new Parameter("@CoTipoCuenta", c.CoTipoCuenta)
            };
            try
            {
                var result = access.ExecuteReader<PlanContableModel>(
                "USP_PLANCONTABLE_SELALLACTIVE"
                , ref parm
                );
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public PlanContableModel GetById(PlanContableModel c)
        {
            Parameter[] parm = new[] {
                new Parameter("@CoPlanContable", c.CoPlanContable ),

            };
            try
            {
                var result = access.ExecuteReader<PlanContableModel>(
                "USP_PLANCONTABLE_SELBYID"
                , ref parm
                ).FirstOrDefault();
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public PlanContableData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Contabilidad);
        }
        public void Dispose() => access.Dispose();
    }
}