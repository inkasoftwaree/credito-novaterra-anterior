using Mozo.Comun.Data;
using Mozo.Comun.Helper.Enu;
using Mozo.Model.Empresa;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	14/11/2022	Created
///</history>
namespace Mozo.EmpresaData
{
    public class BandejaEntradaData : IDisposable
    {
        BaseData access;
        public int UpdateState(BandejaEntradaModel c)
        {
            var parm = new Parameter[] {
            new Parameter("@CoEmpresa", c.CoEmpresa ),
            new Parameter("@CoBandejaEntrada", c.CoBandejaEntrada ),
            new Parameter("@CoEstReg", c.CoEstReg ),
            new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };

            var result = access.ExecuteScalar<int>(
            "USP_BANDEJAENTRADA_UPDATESTATE"
            , ref parm
            );
            return result;

        }


        public int UpdateFavorito(BandejaEntradaModel c)
        {
            var parm = new Parameter[] {
            new Parameter("@CoEmpresa", c.CoEmpresa ),
            new Parameter("@CoBandejaEntrada", c.CoBandejaEntrada ),
            new Parameter("@FlFavorito", c.FlFavorito ),
            new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };

            var result = access.ExecuteScalar<int>(
            "USP_BANDEJAENTRADA_UPDATEFAVORITO"
            , ref parm
            );
            return result;

        }

        public int Delete(BandejaEntradaModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoBandejaEntrada", c.CoBandejaEntrada ),
                 new Parameter("@FlSitReg", c.FlSitReg ),
                new Parameter("@CoUsuEli", c.CoUsuarioLogin)
                };

            var result = access.ExecuteScalar<int>(
            "USP_BANDEJAENTRADA_DELETEBYID"
            , ref parm
            );
            return result;

        }

        public IEnumerable<BandejaEntradaModel> GetAll(BandejaEntradaModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@NoPersona", c.NoPersona ),
                new Parameter("@CoEstReg", c.CoEstReg ),
                new Parameter("@FlFavorito", c.FlFavorito ),
                new Parameter("@FlSitReg", c.FlSitReg ),
            };
            IEnumerable<BandejaEntradaModel> result = access.ExecuteReader<BandejaEntradaModel>(
            "USP_BANDEJAENTRADA_SELALL"
            , ref parm
            );
            return result;

        }

        public BandejaEntradaModel GetById(BandejaEntradaModel c)
        {
            var parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoBandejaEntrada", c.CoBandejaEntrada )
                };

            var result = access.ExecuteReader<BandejaEntradaModel>(
            "USP_BANDEJAENTRADA_SELBYID"
            , ref parm
            ).FirstOrDefault();
            return result;

        }



        public int GetQtUnRead(BandejaEntradaModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa )
                };

            var result = access.ExecuteScalar<int>(
            "USP_BANDEJAENTRADA_SELQTUNREAD"
            , ref parm
            );
            return result;

        }

        public BandejaEntradaData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Empresa);
        }
        public void Dispose() => access.Dispose();

    }
}