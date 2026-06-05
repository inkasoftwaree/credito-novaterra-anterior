using Mozo.Comun.Data;
using Mozo.Comun.Helper.Enu;
using Mozo.Model;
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
    public class ClienteData : IDisposable
    {
        BaseData access;
        public int Insert(ClienteModel c)
        {
            var parm = new Parameter[] {
            new Parameter("@CoEmpresa", c.CoEmpresa ),
            new Parameter("@CoCliente", c.CoCliente ),
            new Parameter("@NoCliente", c.NoCliente ),
            new Parameter("@NoCargo", c.NoCargo ),
            new Parameter("@TxOpinion", c.TxOpinion ),
            new Parameter("@FlOpinion", c.FlOpinion ),
            new Parameter("@CoUsuCre", c.CoUsuarioLogin )
            };


            var result = access.ExecuteScalar<int>(
            "USP_CLIENTE_INSERT"
            , ref parm
            );
            return result;

        }

        public int Update(ClienteModel c)
        {
            var parm = new Parameter[] {
            new Parameter("@CoEmpresa", c.CoEmpresa ),
            new Parameter("@CoCliente", c.CoCliente ),
            new Parameter("@NoCliente", c.NoCliente ),
            new Parameter("@NoCargo", c.NoCargo ),
            new Parameter("@TxOpinion", c.TxOpinion ),
            new Parameter("@FlOpinion", c.FlOpinion ),
            new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };


            var result = access.ExecuteScalar<int>(
            "USP_CLIENTE_UPDATE"
            , ref parm
            );
            return result;

        }

        public int Delete(ClienteModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoCliente", c.CoCliente ),
                new Parameter("@CoUsuEli", c.CoUsuarioLogin)
                };

            var result = access.ExecuteScalar<int>(
            "USP_CLIENTE_DELETEBYID"
            , ref parm
            );
            return result;

        }

        public IEnumerable<ClienteModel> GetAll(ClienteModel c)
        {
            var parm = new Parameter[] {
                   new Parameter("@PageSize", c.PageSize),
                new Parameter("@PageIndex", c.PageIndex),
                 new Parameter("@CoEmpresa", c.CoEmpresa )
            };

            var result = access.ExecuteReader<ClienteModel>(
            "USP_CLIENTE_SELALL"
            , ref parm
            );
            return result;

        }

        public ClienteModel GetById(ClienteModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoCliente", c.CoCliente )
            };

            var result = access.ExecuteReader<ClienteModel>(
            "USP_CLIENTE_SELBYID"
            , ref parm
            ).FirstOrDefault();
            return result;

        }


        public int UpdateArchivo(ClienteModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoCliente", c.CoCliente),
                new Parameter("@NoArchivo", c.NoArchivo ),
                new Parameter("@NoExtension", c.NoExtension),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin)
            };

            int result = access.ExecuteScalar<int>(
            "USP_CLIENTE_UPDATEARCHIVO"
            , ref parm
            );
            return result;

        }
        public int UpdateState(ClienteModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoCliente", c.CoCliente ),
                new Parameter("@CoEstReg", c.CoEstReg ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin)
                };

            var result = access.ExecuteScalar<int>(
            "USP_CLIENTE_UPDATESTATE"
            , ref parm
            );
            return result;

        }

        public ArchivoModel GetByIdArchivo(ClienteModel c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa),
                 new Parameter("@CoCliente", c.CoCliente)
            };

            ArchivoModel i = access.ExecuteReader<ArchivoModel>(
            "USP_CLIENTE_SELBYIDARCHIVO"
            , ref parm
            ).FirstOrDefault();
            return i;

        }

        public ClienteData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Empresa);
        }
        public void Dispose() => access.Dispose();

    }
}