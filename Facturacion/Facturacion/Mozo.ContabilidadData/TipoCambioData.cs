using Mozo.Comun.Data;
using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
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
    public class TipoCambioData : IDisposable
    {
        BaseData access;
        public int Insert(TipoCambioModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoTipoCambio", c.CoTipoCambio),
                new Parameter("@CoMoneda", c.CoMoneda),
                new Parameter("@FeTipoCambio", c.FeTipoCambio.FechaBd()),
                new Parameter("@SsTipoCambioCompra", c.SsTipoCambioCompra),
                new Parameter("@SsTipoCambioVenta", c.SsTipoCambioVenta),
                new Parameter("@FlAutomatico", c.FlAutomatico),
                new Parameter("@CoUsuCre", c.CoUsuarioLogin)
            };
            var result = access.ExecuteScalar<int>(
            "USP_TIPOCAMBIO_INSERT"
            , ref parm
            );
            return result;
        }
        public int InsertByFecha(TipoCambioModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoTipoCambio", c.CoTipoCambio),
                new Parameter("@CoMoneda", c.CoMoneda),
                new Parameter("@FeTipoCambio", c.FeTipoCambio.FechaBd()),
                new Parameter("@CoUsuCre", c.CoUsuarioLogin)
            };
            var result = access.ExecuteScalar<int>(
            "USP_TIPOCAMBIO_INSERTBYFECHA"
            , ref parm
            );
            return result;
        }
        //System.Data.ParameterDirection.Output

        public int Update(TipoCambioModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoTipoCambio", c.CoTipoCambio ),
                new Parameter("@CoMoneda", c.CoMoneda ),
                new Parameter("@FeTipoCambio", c.FeTipoCambio.FechaBd() ),
                new Parameter("@SsTipoCambioCompra", c.SsTipoCambioCompra ),
                new Parameter("@SsTipoCambioVenta", c.SsTipoCambioVenta ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };
            var result = access.ExecuteScalar<int>(
            "USP_TIPOCAMBIO_UPDATE"
            , ref parm
            );
            return result;
        }

        public int Delete(TipoCambioModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoTipoCambio", c.CoTipoCambio ),
                new Parameter("@CoUsuEli", c.CoUsuarioLogin)
            };
            var result = access.ExecuteScalar<int>(
            "USP_TIPOCAMBIO_DELETEBYID"
            , ref parm
            );
            return result;
        }

        public IEnumerable<TipoCambioModel> GetAll(TipoCambioModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@PageSize", c.PageSize),
                new Parameter("@PageIndex", c.PageIndex),
                new Parameter("@FeTipoCambioMes", c.FeTipoCambioMes )
            };
            var result = access.ExecuteReader<TipoCambioModel>(
            "USP_TIPOCAMBIO_SELALL"
            , ref parm
            );
            return result;
        }

        public TipoCambioModel GetById(TipoCambioModel c)
        {
            var parm = new Parameter[] {
               new Parameter("@CoEmpresa", c.CoEmpresa ),
               new Parameter("@CoTipoCambio", c.CoTipoCambio ),
            };
            try
            {
                var result = access.ExecuteReader<TipoCambioModel>(
                "USP_TIPOCAMBIO_SELBYID"
                , ref parm
                ).FirstOrDefault();
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public TipoCambioModel GetLast(TipoCambioModel c)
        {
            Parameter[] parm = new Parameter[] {
               new Parameter("@CoEmpresa", c.CoEmpresa),
               new Parameter("@CoMoneda", c.CoMoneda),
               new Parameter("@FeTipoCambio", c.FeTipoCambio)
            };
            try
            {
                var result = access.ExecuteReader<TipoCambioModel>(
                "USP_TIPOCAMBIO_SELLAST"
                , ref parm
                ).FirstOrDefault();
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public TipoCambioData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Contabilidad);
        }
        public void Dispose() => access.Dispose();

    }
}