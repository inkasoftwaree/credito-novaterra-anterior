using Mozo.Comun.Data;
using Mozo.Comun.Helper.Enu;
using Mozo.Model.Empresa;

namespace Mozo.EmpresaData
{

    public class LocalData : IDisposable
    {
        BaseData access;
        public int Insert(LocalModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoLocal", c.CoLocal),
                new Parameter("@NoLocal", c.NoLocal ),
                new Parameter("@NoDireccion", c.NoDireccion ),
                new Parameter("@NoCodigoPostal", c.NoCodigoPostal),
                new Parameter("@CoUbigeo", c.CoUbigeo ),
                new Parameter("@CoUsuCre", c.CoUsuarioLogin )
            };

            int result = access.ExecuteScalar<int>(
            "USP_LOCAL_INSERT"
            , ref parm
            );
            return result;

        }

        public int Update(LocalModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoLocal", c.CoLocal),
                new Parameter("@NoLocal", c.NoLocal ),
                new Parameter("@NoDireccion", c.NoDireccion ),
                  new Parameter("@NoCodigoPostal", c.NoCodigoPostal ),
                new Parameter("@CoUbigeo", c.CoUbigeo ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };

            int result = access.ExecuteScalar<int>(
            "USP_LOCAL_UPDATE"
            , ref parm
            );
            return result;

        }

        public int UpdateState(LocalModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoLocal", c.CoLocal),
                new Parameter("@CoEstReg", c.CoEstReg ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };


            int result = access.ExecuteScalar<int>(
            "USP_LOCAL_UPDATESTATE"
            , ref parm
            );
            return result;

        }

        public int Delete(LocalModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoLocal", c.CoLocal),
                new Parameter("@CoUsuEli", c.CoUsuarioLogin )
            };


            int result = access.ExecuteScalar<int>(
            "USP_LOCAL_DELETEBYID"
            , ref parm
            );
            return result;

        }

        public IEnumerable<LocalModel> GetAll(LocalModel c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa)
                };

            IEnumerable<LocalModel> r = access.ExecuteReader<LocalModel>(
            "USP_LOCAL_SELALL"
            , ref parm
            );
            return r;

        }

        public IEnumerable<LocalModel> GetAllActivo(LocalModel c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa)
                };

            IEnumerable<LocalModel> r = access.ExecuteReader<LocalModel>(
            "USP_LOCAL_SELALLACTIVE"
            , ref parm
            );
            return r;

        }


        public LocalModel GetById(LocalModel c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa),
                  new Parameter("@CoLocal", c.CoLocal)
                };

            LocalModel i = access.ExecuteReader<LocalModel>(
            "USP_LOCAL_SELBYID"
            , ref parm
            ).FirstOrDefault();
            return i;


        }
        public LocalData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Empresa);
        }
        public void Dispose() => access.Dispose();

    }
}
