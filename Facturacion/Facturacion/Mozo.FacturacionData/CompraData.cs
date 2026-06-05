using Mozo.Comun.Data;
using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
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
    public class CompraData : IDisposable
    {
        BaseData access;
        public int Insert(CompraModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoCompra", c.CoCompra ),
                new Parameter("@CoLocal", c.CoLocal ),
                new Parameter("@CoTipoDocumento", c.CoTipoDocumento ),
                new Parameter("@FlImpuestoIncluyePrecio", c.FlImpuestoIncluyePrecio),
                new Parameter("@NuSerie", c.NuSerie),
                new Parameter("@NuDocumento", c.NuDocumento),
                new Parameter("@FeCompra", c.FeCompra.FechaBd()),
                new Parameter("@FeVencimiento", c.FeVencimiento.FechaBd()),
                new Parameter("@CoMoneda", c.CoMoneda),
                new Parameter("@CoTipoCambio", c.CoTipoCambio),
                new Parameter("@CoProveedor", c.CoProveedor),
                new Parameter("@CoModoPago", c.CoModoPago ),
                new Parameter("@CoMedioPago", c.CoMedioPago ),
                new Parameter("@TxDescripcion", c.TxDescripcion ),
                new Parameter("@CoUsuCre", c.CoUsuarioLogin )
            };

            var result = access.ExecuteScalar<int>(
            "USP_COMPRA_INSERT"
            , ref parm
            );
            return result;

        }

        public int Update(CompraModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoCompra", c.CoCompra ),
                new Parameter("@CoTipoDocumento", c.CoTipoDocumento ),
                new Parameter("@NuSerie", c.NuSerie ),
                new Parameter("@NuDocumento", c.NuDocumento ),
                new Parameter("@FeCompra", c.FeCompra.FechaBd() ),
                new Parameter("@FeVencimiento", c.FeVencimiento.FechaBd() ),
                new Parameter("@CoMoneda", c.CoMoneda),
                new Parameter("@CoTipoCambio", c.CoTipoCambio),
                new Parameter("@CoProveedor", c.CoProveedor ),
                new Parameter("@CoModoPago", c.CoModoPago ),
                new Parameter("@CoMedioPago", c.CoMedioPago ),
                new Parameter("@TxDescripcion", c.TxDescripcion ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };

            var result = access.ExecuteScalar<int>(
            "USP_COMPRA_UPDATE"
            , ref parm
            );
            return result;

        }

        public int Delete(CompraModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoCompra", c.CoCompra ),
                new Parameter("@CoUsuEli", c.CoUsuarioLogin)
            };

            var result = access.ExecuteScalar<int>(
            "USP_COMPRA_DELETEBYID"
            , ref parm
            );
            return result;

        }

        public IEnumerable<CompraModel> GetAll(CompraModel c)
        {
            Parameter[] parm = new[] {
                new Parameter("@CoEmpresa", c.Filter.CoEmpresa),
                new Parameter("@PageSize", c.Filter.PageSize),
                new Parameter("@PageIndex", c.Filter.PageIndex),
                new Parameter("@FeInicio", c.Filter.FeInicio.FechaBd()),
                new Parameter("@FeFinal", c.Filter.FeFinal.FechaBd()),
                new Parameter("@CoTipoDocumento", c.Filter.CoTipoDocumento),
                 new Parameter("@CoModoPago", c.Filter.CoModoPago),
                 new Parameter("@CoProveedor", c.Filter.CoProveedor),
                new Parameter("@NoInputSearch", c.Filter.NoInputSearch)
            };

            var result = access.ExecuteReader<CompraModel>(
            "USP_COMPRA_SELALL"
            , ref parm
            );
            return result;

        }

        public CompraModel GetById(CompraModel c)
        {
            Parameter[] parm = new[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoCompra", c.CoCompra )
            };

            var result = access.ExecuteReader<CompraModel>(
            "USP_COMPRA_SELBYID"
            , ref parm
            ).FirstOrDefault();
            return result;

        }

        public CompraData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Facturacion);
        }
        public void Dispose() => access.Dispose();

    }
}