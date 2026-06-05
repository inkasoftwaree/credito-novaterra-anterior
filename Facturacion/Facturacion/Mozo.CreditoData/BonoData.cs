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
/// t[Jonatan Abregu]	30/06/2022	Created
///</history>
namespace Mozo.CreditoData
{
    public partial class BonoData : IDisposable
    {
        BaseData access;
        public int Insert(BonoModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoBono", c.CoBono ),
                new Parameter("@FeBono", c.FeBono.FechaBd() ),
                new Parameter("@SsBono", c.SsBono ),
                new Parameter("@CoEntidad", c.CoEntidad ),
                new Parameter("@CoTipoBono", c.CoTipoBono ),
                new Parameter("@FlBonoActual", c.FlBonoActual ),
                new Parameter("@CoUsuCre", c.CoUsuarioLogin )
            };
            var result = access.ExecuteScalar<int>(
            "USP_BONO_INSERT"
            , ref parm
            );
            return result;
        }

        public int Update(BonoModel c)
        {
            var parm = new Parameter[] {
            new Parameter("@CoEmpresa", c.CoEmpresa ),
            new Parameter("@CoBono", c.CoBono ),
            new Parameter("@FeBono", c.FeBono.FechaBd() ),
            new Parameter("@SsBono", c.SsBono ),
            new Parameter("@CoEntidad", c.CoEntidad ),
            new Parameter("@CoTipoBono", c.CoTipoBono ),
            new Parameter("@FlBonoActual", c.FlBonoActual ),
            new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };
            var result = access.ExecuteScalar<int>(
            "USP_BONO_UPDATE"
            , ref parm
            );
            return result;
        }

        public int UpdateState(BonoModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoBono", c.CoBono ),
                new Parameter("@CoEstReg", c.CoEstReg ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };
            var result = access.ExecuteScalar<int>(
            "USP_BONO_UPDATESTATE"
            , ref parm
            );
            return result;
        }

        public int Delete(BonoModel c)
        {
            var parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa ),
            new Parameter("@CoBono", c.CoBono ),
            new Parameter("@CoUsuEli", c.CoUsuarioLogin)
            };
            var result = access.ExecuteScalar<int>(
            "USP_BONO_DELETEBYID"
            , ref parm
            );
            return result;
        }

        public IEnumerable<BonoModel> GetAll(BonoModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@PageSize", c.PageSize),
                new Parameter("@PageIndex", c.PageIndex)
            };
            var result = access.ExecuteReader<BonoModel>(
            "USP_BONO_SELALL"
            , ref parm
            );
            return result;
        }

        public IEnumerable<BonoModel> GetActiveAll(BonoModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa )
            };
            var result = access.ExecuteReader<BonoModel>(
            "USP_BONO_SELACTIVEALL"
            , ref parm
            );
            return result;
        }

        public BonoModel GetById(BonoModel c)
        {
            var parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoBono", c.CoBono )
            };
            try
            {
                var result = access.ExecuteReader<BonoModel>(
                "USP_BONO_SELBYID"
                , ref parm
                ).FirstOrDefault();
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public BonoData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Urbano);
        }
        public void Dispose() => access.Dispose();

    }




}