using Mozo.Comun.Data;
using Mozo.Comun.Helper.Enu;
using Mozo.Model.Inventario;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	14/11/2022	Created
///</history>
namespace Mozo.InventarioData
{
    public class ArticuloPrecioData : IDisposable
    {
        BaseData access;
        public int Insert(ArticuloPrecioModel c)
        {
            var parm = new Parameter[] {
            new Parameter("@CoEmpresa", c.CoEmpresa ),
            new Parameter("@CoArticuloPrecio", c.CoArticuloPrecio ),
            new Parameter("@CoTipoPrecio", c.CoTipoPrecio ),
            new Parameter("@CoArticulo", c.CoArticulo ),
            new Parameter("@PqMargen", c.PqMargen ),
            new Parameter("@CoUsuCre", c.CoUsuarioLogin )
            };
            var result = access.ExecuteScalar<int>(
            "USP_ARTICULOPRECIO_INSERT"
            , ref parm
            );
            return result;
        }

        public int Update(ArticuloPrecioModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                 new Parameter("@CoArticuloPrecio", c.CoArticuloPrecio ),
                new Parameter("@CoTipoPrecio", c.CoTipoPrecio ),
                new Parameter("@CoArticulo", c.CoArticulo ),
                new Parameter("@PqMargen", c.PqMargen ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin )
             };
            var result = access.ExecuteScalar<int>(
            "USP_ARTICULOPRECIO_UPDATE"
            , ref parm
            );
            return result;
        }

        public int UpdateState(ArticuloPrecioModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoArticuloPrecio", c.CoArticuloPrecio ),
                new Parameter("@CoEstReg", c.CoEstReg ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin)
            };
            try
            {
                var result = access.ExecuteScalar<int>(
                "USP_ARTICULOPRECIO_UPDATESTATE"
                , ref parm
                );
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int Delete(ArticuloPrecioModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoArticuloPrecio", c.CoArticuloPrecio ),
                new Parameter("@CoUsuEli", c.CoUsuarioLogin)
                };
            var result = access.ExecuteScalar<int>(
            "USP_ARTICULOPRECIO_DELETEBYID"
            , ref parm
            );
            return result;
        }

        public IEnumerable<ArticuloPrecioModel> GetAll(ArticuloPrecioModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoArticulo", c.CoArticulo)
            };
            var result = access.ExecuteReader<ArticuloPrecioModel>(
            "USP_ARTICULOPRECIO_SELALL"
            , ref parm
            );
            return result;
        }

        public ArticuloPrecioModel GetById(ArticuloPrecioModel c)
        {
            var parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoArticuloPrecio", c.CoArticuloPrecio ),
            };
            try
            {
                var result = access.ExecuteReader<ArticuloPrecioModel>(
                "USP_ARTICULOPRECIO_SELBYID"
                , ref parm
                ).FirstOrDefault();
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public ArticuloPrecioData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Inventario);
        }
        public void Dispose() => access.Dispose();
    }
}