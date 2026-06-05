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
/// t[Jonatan Abregu]	16/11/2021	Created
///</history>
namespace Mozo.CreditoData
{
    //   	@CoEmpresa int,	
    //@CoCredito int,
    //@CoComision int,
    //@FePago varchar(8),
    //@SsMonto decimal (18, 2),
    //@TxDescripcion Varchar(400),
    public partial class ComisionData : IDisposable
    {
        BaseData access;
        public int Insert(ComisionModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoCredito", c.CoCredito ),
                new Parameter("@CoComision", c.CoComision ),
                  new Parameter("@CoEstadoBono", c.CoEstadoBono ),
                new Parameter("@FePago", c.FePago.FechaBd() ),
                new Parameter("@SsMonto", c.SsMonto ),
                new Parameter("@TxDescripcion", c.TxDescripcion ),
                 new Parameter("@FlPagado", c.FlPagado ),
                new Parameter("@CoUsuCre", c.CoUsuarioLogin )
                };
            var result = access.ExecuteScalar<int>(
            "USP_COMISION_INSERT"
            , ref parm
            );
            return result;
        }

        public int Update(ComisionModel c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoCredito", c.CoCredito ),
                new Parameter("@CoComision", c.CoComision ),
                   new Parameter("@CoEstadoBono", c.CoEstadoBono ),
                new Parameter("@FePago", c.FePago.FechaBd() ),
                new Parameter("@SsMonto", c.SsMonto ),
                new Parameter("@TxDescripcion", c.TxDescripcion ),
                  new Parameter("@FlPagado", c.FlPagado ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };
            var result = access.ExecuteScalar<int>(
            "USP_COMISION_UPDATE"
            , ref parm
            );
            return result;
        }

        public int UpdateState(ComisionModel c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoComision", c.CoComision ),
                 new Parameter("@CoEstReg", c.CoEstReg ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };
            var result = access.ExecuteScalar<int>(
            "USP_COMISION_UPDATESTATE"
            , ref parm
            );
            return result;
        }



        public int Delete(ComisionModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoComision", c.CoComision ),
                new Parameter("@CoUsuEli", c.CoUsuarioLogin)
            };
            var result = access.ExecuteScalar<int>(
            "USP_COMISION_DELETEBYID"
            , ref parm
            );
            return result;
        }

        public IEnumerable<ComisionModel> GetAll(ComisionModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoCredito", c.CoCredito )
            };
            var result = access.ExecuteReader<ComisionModel>(
            "USP_COMISION_SELALL"
            , ref parm
            );
            return result;
        }



        public ComisionModel GetById(ComisionModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoComision", c.CoComision )
            };
            try
            {
                var result = access.ExecuteReader<ComisionModel>(
                "USP_COMISION_SELBYID"
                , ref parm
                ).FirstOrDefault();
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public ComisionData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Urbano);
        }
        public void Dispose() => access.Dispose();
    }
}