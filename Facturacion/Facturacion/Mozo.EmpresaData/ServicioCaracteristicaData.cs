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
    public class ServicioCaracteristicaData : IDisposable
    {
        BaseData access;
        public int Insert(ServicioCaracteristicaModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoServicioCaracteristica", c.CoServicioCaracteristica ),
                new Parameter("@CoServicio", c.CoServicio ),
                 new Parameter("@NuOrden", c.NuOrden ),
                new Parameter("@NoTitulo", c.NoTitulo ),
                new Parameter("@TxDescripcion", c.TxDescripcion ),
                new Parameter("@CoUsuCre", c.CoUsuarioLogin )
            };
            var result = access.ExecuteScalar<int>(
            "USP_SERVICIOCARACTERISTICA_INSERT"
            , ref parm
            );
            return result;
        }

        public int Update(ServicioCaracteristicaModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoServicioCaracteristica", c.CoServicioCaracteristica ),
                new Parameter("@CoServicio", c.CoServicio ),
                new Parameter("@NuOrden", c.NuOrden ),
                new Parameter("@NoTitulo", c.NoTitulo ),
                new Parameter("@TxDescripcion", c.TxDescripcion ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };
            var result = access.ExecuteScalar<int>(
            "USP_SERVICIOCARACTERISTICA_UPDATE"
            , ref parm
            );
            return result;
        }
        public int UpdateArchivo(ServicioCaracteristicaModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoServicioCaracteristica", c.CoServicioCaracteristica),
                new Parameter("@NoArchivo", c.NoArchivo ),
                new Parameter("@NoExtension", c.NoExtension),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin)
            };

            int result = access.ExecuteScalar<int>(
            "USP_SERVICIOCARACTERISTICA_UPDATEARCHIVO"
            , ref parm
            );
            return result;

        }


        public int UpdateState(ServicioCaracteristicaModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoServicioCaracteristica", c.CoServicioCaracteristica ),
                new Parameter("@CoEstReg", c.CoEstReg ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin)
                };

            var result = access.ExecuteScalar<int>(
            "USP_SERVICIOCARACTERISTICA_UPDATESTATE"
            , ref parm
            );
            return result;

        }
        public int Delete(ServicioCaracteristicaModel c)
        {
            var parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoServicioCaracteristica", c.CoServicioCaracteristica ),
                new Parameter("@CoUsuEli", c.CoUsuarioLogin)
            };
            var result = access.ExecuteScalar<int>(
            "USP_SERVICIOCARACTERISTICA_DELETEBYID"
            , ref parm
            );
            return result;
        }

        public IEnumerable<ServicioCaracteristicaModel> GetAll(ServicioCaracteristicaModel c)
        {
            var parm = new Parameter[] {
                      new Parameter("@CoEmpresa", c.CoEmpresa ),
                      new Parameter("@CoServicio", c.CoServicio )
            };
            var result = access.ExecuteReader<ServicioCaracteristicaModel>(
            "USP_SERVICIOCARACTERISTICA_SELALL"
            , ref parm
            );
            return result;
        }



        public ServicioCaracteristicaModel GetById(ServicioCaracteristicaModel c)
        {
            var parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoServicioCaracteristica", c.CoServicioCaracteristica )
            };
            try
            {
                var result = access.ExecuteReader<ServicioCaracteristicaModel>(
                "USP_SERVICIOCARACTERISTICA_SELBYID"
                , ref parm
                ).FirstOrDefault();
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public ServicioCaracteristicaData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Empresa);
        }
        public void Dispose() => access.Dispose();

    }
}