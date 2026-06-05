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
    public class VentaData : IDisposable
    {
        BaseData access;
        public int Insert(VentaModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoVenta", c.CoVenta ),
                new Parameter("@CoLocal", c.CoLocal ),
                new Parameter("@CoTipoDocumento", c.CoTipoDocumento ),
                new Parameter("@NuSerie", c.NuSerie ),
                new Parameter("@NuDocumento", c.NuDocumento ),
                new Parameter("@FeVenta", c.FeVenta ),
                new Parameter("@FeVencimiento", c.FeVencimiento ),
                new Parameter("@CoMoneda", c.CoMoneda ),
                new Parameter("@CoTipoCambio", c.CoTipoCambio ),
                new Parameter("@CoCliente", c.CoCliente ),
                new Parameter("@CoModoPago", c.CoModoPago ),
                new Parameter("@CoMedioPago", c.CoMedioPago ),
                new Parameter("@TxDescripcion", c.TxDescripcion ),
                new Parameter("@CoUsuCre", c.CoUsuarioLogin )
            };
            try
            {
                var result = access.ExecuteScalar<int>(
                "USP_VENTA_INSERT"
                , ref parm
                );
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int Update(VentaModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoVenta", c.CoVenta ),
                new Parameter("@CoTipoDocumento", c.CoTipoDocumento ),
                new Parameter("@NuSerie", c.NuSerie ),
                new Parameter("@NuDocumento", c.NuDocumento ),
                new Parameter("@FeVenta", c.FeVenta ),
                new Parameter("@FeVencimiento", c.FeVencimiento ),
                new Parameter("@CoMoneda", c.CoMoneda ),
                new Parameter("@CoTipoCambio", c.CoTipoCambio ),
                new Parameter("@CoCliente", c.CoCliente ),
                new Parameter("@CoModoPago", c.CoModoPago ),
                new Parameter("@CoMedioPago", c.CoMedioPago ),
                new Parameter("@TxDescripcion", c.TxDescripcion ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };
            try
            {
                var result = access.ExecuteScalar<int>(
                "USP_VENTA_UPDATE"
                , ref parm
                );
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int UpdateState(VentaModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoVenta", c.CoVenta),
                new Parameter("@CoEstReg", c.CoEstReg),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin)
            };

            var result = access.ExecuteScalar<int>(
            "USP_VENTA_UPDATESTATE"
            , ref parm
            );
            return result;

        }

        public int Delete(VentaModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoVenta", c.CoVenta ),
                new Parameter("@CoUsuEli", c.CoUsuarioLogin)
            };
            try
            {
                var result = access.ExecuteScalar<int>(
                "USP_VENTA_DELETEBYID"
                , ref parm
                );
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public IEnumerable<VentaModel> GetAll(VentaModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.Filter.CoEmpresa ),
                new Parameter("@PageSize", c.Filter.PageSize),
                new Parameter("@PageIndex", c.Filter.PageIndex),
                new Parameter("@CoTipoDocumento", c.Filter.CoTipoDocumento),
                new Parameter("@FeInicio", c.Filter.FeInicio),
                new Parameter("@FeFinal", c.Filter.FeFinal),
                new Parameter("@CoCliente", c.CoCliente),
                new Parameter("@NuNotaSalida", c.NuNotaSalida),
                new Parameter("@CoEstReg", c.CoEstReg),
                new Parameter("@NoInputSearch", c.Filter.NoInputSearch)
            };
            try
            {
                var result = access.ExecuteReader<VentaModel>(
                "USP_VENTA_SELALL"
                , ref parm
                );
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public VentaModel GetById(VentaModel c)
        {
            var parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa ),
                 new Parameter("@CoVenta", c.CoVenta )
            };
            try
            {
                var result = access.ExecuteReader<VentaModel>(
                "USP_VENTA_SELBYID"
                , ref parm
                ).FirstOrDefault();
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public VentaData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Facturacion);
        }
        public void Dispose() => access.Dispose();

    }
}