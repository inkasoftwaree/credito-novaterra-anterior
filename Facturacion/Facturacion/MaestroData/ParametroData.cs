using Mozo.Comun.Data;
using Mozo.Comun.Helper.Enu;
using Mozo.Model.Maestro;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	14/11/2022	Created
///</history>
namespace Mozo.MaestroData
{
    public class ParametroData : IDisposable
    {
        BaseData access;


        public int InsertAndUpdate(ParametroModel c)
        {
            Parameter[] parm =  {
                new ("@CoEmpresa", c.CoEmpresa),
                new ("@CoParametro", c.CoParametro),
                new ("@CoModuloParametro", c.CoModuloParametro),
                new ("@NoValor", c.NoValor ),
                new ("@CoUsuMod", c.CoUsuarioLogin),

            };

            int result = access.ExecuteScalar<int>(
            "USP_PARAMETRO_INSERTANDUPDATE"
            , ref parm
            );
            return result;

        }



        /// <summary>
        /// Retorna los parametros de la empresa, se le envia elcodigo de la empresa
        /// </summary>
        /// <param name="c"></param>
        /// <returns></returns>
        public IEnumerable<ParametroModel> GetAll(ParametroModel c)
        {
            Parameter[] parm =  {
                 new ("@CoEmpresa", c.CoEmpresa),
                  new ("@CoModulo", c.CoModulo)
                };

            IEnumerable<ParametroModel> r = access.ExecuteReader<ParametroModel>(
            "USP_PARAMETRO_SELALL"
            , ref parm
            );
            return r;


        }

        public ParametroModel GetById(ParametroModel c)
        {
            Parameter[] parm =  {
                 new ("@CoEmpresa", c.CoEmpresa),
                 new ("@CoModulo", c.CoModulo),
                  new ("@CoModuloParametro", c.CoModuloParametro)
                };

            ParametroModel i = access.ExecuteReader<ParametroModel>(
            "USP_PARAMETRO_SELBYID"
            , ref parm
            ).FirstOrDefault();
            return i;


        }

        public ParametroModel GetByCampo(ParametroModel c)
        {
            Parameter[] parm =  {
                 new ("@CoEmpresa", c.CoEmpresa),
                 new ("@NoCampo", c.NoCampo)
                };

            ParametroModel i = access.ExecuteReader<ParametroModel>(
            "USP_PARAMETRO_GETBYCAMPO"
            , ref parm
            ).FirstOrDefault();
            return i;


        }

        public ParametroData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Maestro);
        }
        public void Dispose() => access.Dispose();


    }
}