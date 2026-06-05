using Mozo.Comun.Data;
using Mozo.Comun.Helper.Enu;
using Mozo.Model.Facturacion;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	14/11/2022	Created
///</history>
namespace Mozo.FacturacionData
{
    public class CompraDetalleData : IDisposable
    {
        BaseData access;
        public int Insert(CompraDetalleModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoCompraDetalle", c.CoCompraDetalle),
                new Parameter("@CoCompra", c.CoCompra),
                new Parameter("@NuOrden", c.NuOrden),
                new Parameter("@CoArticulo", c.CoArticulo),
                new Parameter("@QtArticulo", c.QtArticulo),
                new Parameter("@SsPrecioIngresado", c.SsPrecioIngresado),
                new Parameter("@CoImpuesto", c.CoImpuesto),
                new Parameter("@PqImpuesto", c.PqImpuesto),
                new Parameter("@SsImpuesto", c.SsImpuesto),
                new Parameter("@PqDescuento", c.PqDescuento),
                new Parameter("@SsDescuento", c.SsDescuento),
                new Parameter("@CoLocal", c.CoLocal),
                new Parameter("@CoAlmacen", c.CoAlmacen),
                new Parameter("@NoSerie", c.NoSerie),
                new Parameter("@CoUsuCre", c.CoUsuarioLogin)
            };

            var result = access.ExecuteScalar<int>(
            "USP_COMPRADETALLE_INSERT"
            , ref parm
            );
            return result;

        }

        public int Update(CompraDetalleModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoCompraDetalle", c.CoCompraDetalle ),
                new Parameter("@CoCompra", c.CoCompra ),
                new Parameter("@NuOrden", c.NuOrden ),
                new Parameter("@CoArticulo", c.CoArticulo ),
                new Parameter("@QtArticulo", c.QtArticulo ),
                new Parameter("@SsPrecioIngresado", c.SsPrecioIngresado ),
                new Parameter("@CoImpuesto", c.CoImpuesto ),
                new Parameter("@PqImpuesto", c.PqImpuesto ),
                new Parameter("@SsImpuesto", c.SsImpuesto ),
                new Parameter("@PqDescuento", c.PqDescuento ),
                new Parameter("@SsDescuento", c.SsDescuento ),
                new Parameter("@CoLocal", c.CoLocal),
                new Parameter("@CoAlmacen", c.CoAlmacen),
                new Parameter("@NoSerie", c.NoSerie),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };

            var result = access.ExecuteScalar<int>(
            "USP_COMPRADETALLE_UPDATE"
            , ref parm
            );
            return result;

        }

        public int UpdateState(CompraDetalleModel c)
        {
            Parameter[] parm = new[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoCompraDetalle", c.CoCompraDetalle ),
                new Parameter("@CoEstReg", c.CoEstReg ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };
            var result = access.ExecuteScalar<int>(
              "USP_COMPRADETALLE_UPDATESTATE"
              , ref parm
              );
            return result;
        }

        public int Delete(CompraDetalleModel c)
        {
            Parameter[] parm = new[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoCompraDetalle", c.CoCompraDetalle),
                new Parameter("@CoUsuEli", c.CoUsuarioLogin),
                new Parameter("@FlDeleteDetalle" ,1)
            };

            var result = access.ExecuteScalar<int>(
            "USP_COMPRADETALLE_DELETEBYID"
            , ref parm
            );
            return result;

        }

        public IEnumerable<CompraDetalleModel> GetAll(CompraDetalleModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                 new Parameter("@CoCompra", c.CoCompra )
            };

            var result = access.ExecuteReader<CompraDetalleModel>(
            "USP_COMPRADETALLE_SELALL"
            , ref parm
            );
            return result;

        }

        public CompraDetalleModel GetById(CompraDetalleModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoCompraDetalle", c.CoCompraDetalle ),
            };

            var result = access.ExecuteReader<CompraDetalleModel>(
            "USP_COMPRADETALLE_SELBYID"
            , ref parm
            ).FirstOrDefault();
            return result;

        }
        public CompraDetalleData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Facturacion);
        }
        public void Dispose() => access.Dispose();
    }
}