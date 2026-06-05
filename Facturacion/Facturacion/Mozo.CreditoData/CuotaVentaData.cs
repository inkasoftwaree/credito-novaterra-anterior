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
namespace Mozo.CreditoData
{
    public partial class CuotaVentaData : IDisposable
    {
        BaseData access;
        public int Insert(CuotaVentaModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoProyecto", c.CoProyecto ),
                new Parameter("@CoCredito", c.CoCredito ),
                new Parameter("@CoCuotaVenta", c.CoCuotaVenta ),
                new Parameter("@CoCuota", c.CoCuota),
                new Parameter("@CoVenta", c.CoVenta),
                new Parameter("@SsMonto", c.SsMonto),
                new Parameter("@CoUsuCre", c.CoUsuarioLogin)
            };
            return access.ExecuteScalar<int>("USP_CUOTAVENTA_INSERT", ref parm);
        }


        public int Delete(CuotaVentaModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoCuotaVenta", c.CoCuotaVenta ),
                new Parameter("@CoUsuEli", c.CoUsuarioLogin)
            };
            var result = access.ExecuteScalar<int>(
            "USP_CUOTAVENTA_DELETEBYID"
            , ref parm
            );
            return result;
        }

        public IEnumerable<CuotaVentaModel> GetAllByCuota(CuotaVentaModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
               new Parameter("@CoCuota", c.CoCuota )
            };
            var result = access.ExecuteReader<CuotaVentaModel>(
            "USP_CUOTAVENTA_SELALLBYCUOTA"
            , ref parm
            );
            return result;
        }

        public IEnumerable<CuotaVentaModel> GetAllByVenta(CuotaVentaModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
               new Parameter("@CoVenta", c.CoVenta)
            };
            var result = access.ExecuteReader<CuotaVentaModel>(
            "USP_CUOTAVENTA_SELALLBYVENTA"
            , ref parm
            );
            return result;
        }


        public CuotaVentaModel Exist(CuotaVentaModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoProyecto", c.CoProyecto),
                new Parameter("@CoCredito", c.CoCredito),
                new Parameter("@CoCuota", c.CoCuota),
                new Parameter("@CoVenta", c.CoVenta)
            };
            var result = access.ExecuteReader<CuotaVentaModel>(
            "USP_CUOTAVENTA_EXIST"
            , ref parm
            ).FirstOrDefault();
            return result;
        }



        public CuotaVentaModel GetById(CuotaVentaModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoCuotaVenta ", c.CoCuotaVenta  ),
            };
            try
            {
                var result = access.ExecuteReader<CuotaVentaModel>(
                "USP_CUOTAVENTA_SELBYID"
                , ref parm
                ).FirstOrDefault();
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public CuotaVentaData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Urbano);
        }
        public void Dispose() => access.Dispose();
    }
}