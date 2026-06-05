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
    public class ServicioData : IDisposable
    {
        BaseData access;
        public int Insert(ServicioModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoServicio", c.CoServicio ),
                new Parameter("@CoTipo", c.CoTipo ),
                new Parameter("@CoSubTipo", c.CoSubTipo ),
                new Parameter("@NoTitulo", c.NoTitulo ),
                new Parameter("@TxDescripcion", c.TxDescripcion),
                  new Parameter("@TxDescripcionCorta", c.TxDescripcionCorta),
                new Parameter("@FlMuestraImagen", c.FlMuestraImagen ),
                new Parameter("@CoUsuCre", c.CoUsuarioLogin )
            };

            var result = access.ExecuteScalar<int>(
            "USP_SERVICIO_INSERT"
            , ref parm
            );
            return result;

        }

        public int Update(ServicioModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoServicio", c.CoServicio ),
                new Parameter("@CoTipo", c.CoTipo ),
                new Parameter("@CoSubTipo", c.CoSubTipo ),
                new Parameter("@NoTitulo", c.NoTitulo ),
                new Parameter("@TxDescripcion", c.TxDescripcion ),
                  new Parameter("@TxDescripcionCorta", c.TxDescripcionCorta),
                new Parameter("@FlMuestraImagen", c.FlMuestraImagen ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };

            var result = access.ExecuteScalar<int>(
            "USP_SERVICIO_UPDATE"
            , ref parm
            );
            return result;

        }

        public int UpdateArchivo(ServicioModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoServicio", c.CoServicio),
                new Parameter("@NoArchivo", c.NoArchivo ),
                new Parameter("@NoExtension", c.NoExtension),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin)
            };

            int result = access.ExecuteScalar<int>(
            "USP_SERVICIO_UPDATEARCHIVO"
            , ref parm
            );
            return result;

        }


        public int UpdateState(ServicioModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoServicio", c.CoServicio ),
                new Parameter("@CoEstReg", c.CoEstReg ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin)
                };

            var result = access.ExecuteScalar<int>(
            "USP_SERVICIO_UPDATESTATE"
            , ref parm
            );
            return result;

        }

        public int Delete(ServicioModel c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoServicio", c.CoServicio ),
                new Parameter("@CoUsuEli", c.CoUsuarioLogin)
                };

            var result = access.ExecuteScalar<int>(
            "USP_SERVICIO_DELETEBYID"
            , ref parm
            );
            return result;

        }

        public IEnumerable<ServicioModel> GetAll(ServicioModel c)
        {
            Parameter[] parm = new Parameter[] {
                   new Parameter("@PageSize", c.PageSize),
                new Parameter("@PageIndex", c.PageIndex),
             new Parameter("@CoEmpresa", c.CoEmpresa )
            };

            var result = access.ExecuteReader<ServicioModel>(
            "USP_SERVICIO_SELALL"
            , ref parm
            );
            return result;

        }

        public ServicioModel GetById(ServicioModel c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoServicio", c.CoServicio ),
                };

            var result = access.ExecuteReader<ServicioModel>(
            "USP_SERVICIO_SELBYID"
            , ref parm
            ).FirstOrDefault();
            return result;

        }





        public ArchivoModel GetByIdArchivo(ServicioModel c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa),
                 new Parameter("@CoServicio", c.CoServicio)
            };

            ArchivoModel i = access.ExecuteReader<ArchivoModel>(
            "USP_SERVICIO_SELBYIDARCHIVO"
            , ref parm
            ).FirstOrDefault();
            return i;

        }

        public ServicioData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Empresa);
        }
        public void Dispose() => access.Dispose();



    }

}