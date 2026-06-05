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
    public class ProductoTerminadoData : IDisposable
    {
        BaseData access;
        public int Insert(ProductoTerminadoModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoProductoTerminado", c.CoProductoTerminado ),
                new Parameter("@NuOrden", c.NuOrden ),
                new Parameter("@CoArticuloPadre", c.CoArticuloPadre ),
                new Parameter("@CoArticulo", c.CoArticulo ),
                new Parameter("@QtArticulo", c.QtArticulo ),
                new Parameter("@CoUsuCre", c.CoUsuarioLogin )
            };
            var result = access.ExecuteScalar<int>(
            "USP_PRODUCTOTERMINADO_INSERT"
            , ref parm
            );
            return result;
        }

        public int Update(ProductoTerminadoModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoProductoTerminado", c.CoProductoTerminado ),
                new Parameter("@NuOrden", c.NuOrden ),
                new Parameter("@CoArticuloPadre", c.CoArticuloPadre ),
                new Parameter("@CoArticulo", c.CoArticulo ),
                new Parameter("@QtArticulo", c.QtArticulo ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };
            var result = access.ExecuteScalar<int>(
            "USP_PRODUCTOTERMINADO_UPDATE"
            , ref parm
            );
            return result;
        }

        public int Delete(ProductoTerminadoModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoProductoTerminado", c.CoProductoTerminado ),
                new Parameter("@CoUsuEli", c.CoUsuarioLogin)
            };
            var result = access.ExecuteScalar<int>(
            "USP_PRODUCTOTERMINADO_DELETEBYID"
            , ref parm
            );
            return result;
        }

        public IEnumerable<ProductoTerminadoModel> GetAll(ProductoTerminadoModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoArticuloPadre", c.CoArticuloPadre),
            };
            var result = access.ExecuteReader<ProductoTerminadoModel>(
            "USP_PRODUCTOTERMINADO_SELALL"
            , ref parm
            );
            return result;
        }

        public ProductoTerminadoModel GetById(ProductoTerminadoModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoProductoTerminado", c.CoProductoTerminado )
            };
            try
            {
                var result = access.ExecuteReader<ProductoTerminadoModel>(
                "USP_PRODUCTOTERMINADO_SELBYID"
                , ref parm
                ).FirstOrDefault();
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public ProductoTerminadoData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Inventario);
        }
        public void Dispose() => access.Dispose();
    }
}