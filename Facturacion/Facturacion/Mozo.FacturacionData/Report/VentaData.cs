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
namespace Mozo.FacturacionData.Report
{
    public class VentaData : IDisposable
    {
        BaseData access;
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
            var result = access.ExecuteReader<VentaModel>(
                "USP_VENTA_RPTALL"
                , ref parm
                );
            return result;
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
                "USP_VENTA_RPTBYID"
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