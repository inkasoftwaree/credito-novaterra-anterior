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
    public class VentaDetalleData : IDisposable
    {
        BaseData access;
        public int Insert(VentaDetalleModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoVentaDetalle", c.CoVentaDetalle ),
                new Parameter("@CoVenta", c.CoVenta ),
                new Parameter("@CoArticulo", c.CoArticulo ),
                new Parameter("@QtArticulo", c.QtArticulo ),
                new Parameter("@SsPrecioIngresado", c.SsPrecioIngresado ),
                new Parameter("@CoImpuesto", c.CoImpuesto ),
                new Parameter("@PqImpuesto", c.PqImpuesto ),
                new Parameter("@SsImpuesto", c.SsImpuesto ),
                new Parameter("@PqDescuento", c.PqDescuento ),
                new Parameter("@SsDescuento", c.SsDescuento ),
                new Parameter("@CoLocal", c.CoLocal ),
                new Parameter("@CoAlmacen", c.CoAlmacen ),
                new Parameter("@NoSerie", c.NoSerie ),
                new Parameter("@CoUsuCre", c.CoUsuarioLogin )
            };
            var result = access.ExecuteScalar<int>(
                 "USP_VENTADETALLE_INSERT"
                 , ref parm
                 );
            return result;
        }

        public int Update(VentaDetalleModel c)
        {
            Parameter[] parm = new[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoVentaDetalle", c.CoVentaDetalle ),
                new Parameter("@CoVenta", c.CoVenta ),
                new Parameter("@CoArticulo", c.CoArticulo ),
                new Parameter("@QtArticulo", c.QtArticulo ),
                new Parameter("@SsPrecioIngresado", c.SsPrecioIngresado ),
                new Parameter("@CoImpuesto", c.CoImpuesto ),
                new Parameter("@PqImpuesto", c.PqImpuesto ),
                new Parameter("@SsImpuesto", c.SsImpuesto ),
                new Parameter("@PqDescuento", c.PqDescuento ),
                new Parameter("@SsDescuento", c.SsDescuento ),
                new Parameter("@CoLocal", c.CoLocal ),
                new Parameter("@CoAlmacen", c.CoAlmacen ),
                new Parameter("@NoSerie", c.NoSerie ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };
            var result = access.ExecuteScalar<int>(
               "USP_VENTADETALLE_UPDATE"
               , ref parm
               );
            return result;
        }

        public int UpdateState(VentaDetalleModel c)
        {
            Parameter[] parm = new[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoVentaDetalle", c.CoVentaDetalle ),
                new Parameter("@CoEstReg", c.CoEstReg ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };
            var result = access.ExecuteScalar<int>(
               "USP_VENTADETALLE_UPDATESTATE"
               , ref parm
               );
            return result;
        }

        public int Delete(VentaDetalleModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoVentaDetalle", c.CoVentaDetalle ),
                new Parameter("@CoUsuEli", c.CoUsuarioLogin),
                new Parameter("@FlDeleteDetalle", 1)
            };
            var result = access.ExecuteScalar<int>(
                 "USP_VENTADETALLE_DELETEBYID"
                 , ref parm
                 );
            return result;
        }

        public IEnumerable<VentaDetalleModel> GetAll(VentaDetalleModel c)
        {
            Parameter[] parm = new[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoVenta", c.CoVenta)
            };
            var result = access.ExecuteReader<VentaDetalleModel>(
                "USP_VENTADETALLE_SELALL"
                , ref parm
                );
            return result;
        }

        public VentaDetalleModel GetById(VentaDetalleModel c)
        {
            Parameter[] parm = new[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoVentaDetalle", c.CoVentaDetalle)
            };
            var result = access.ExecuteReader<VentaDetalleModel>(
              "USP_VENTADETALLE_SELBYID"
              , ref parm
              ).FirstOrDefault();
            return result;
        }

        public VentaDetalleData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Facturacion);
        }
        public void Dispose() => access.Dispose();

    }
}