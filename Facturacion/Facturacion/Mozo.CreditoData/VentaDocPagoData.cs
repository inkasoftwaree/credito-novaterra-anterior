using Mozo.Comun.Data;
using Mozo.Comun.Helper.Enu;
using Mozo.Model.Urbano;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	05/02/2022	Created
///</history>
namespace Mozo.CreditoData
{
    public partial class VentaDocPagoData : IDisposable
    {
        BaseData access;
        public int Insert(VentaDocPagoModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoCredito", c.CoCredito ),
                new Parameter("@CoVentaDocPago", c.CoVentaDocPago ),
                new Parameter("@CoVenta", c.CoVenta),
                new Parameter("@CoDocPago", c.CoDocPago),
                new Parameter("@CoUsuCre", c.CoUsuarioLogin)
            };
            return access.ExecuteScalar<int>("USP_VENTADOCPAGO_INSERT", ref parm);
        }


        public int Delete(VentaDocPagoModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoVentaDocPago", c.CoVentaDocPago ),
                new Parameter("@CoUsuEli", c.CoUsuarioLogin)
            };
            var result = access.ExecuteScalar<int>(
            "USP_VENTADOCPAGO_DELETEBYID"
            , ref parm
            );
            return result;
        }


        public VentaDocPagoModel GetById(VentaDocPagoModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoVentaDocPago ", c.CoVentaDocPago  ),
            };
            try
            {
                var result = access.ExecuteReader<VentaDocPagoModel>(
                "USP_VENTADOCPAGO_SELBYID"
                , ref parm
                ).FirstOrDefault();
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public VentaDocPagoModel Exist(VentaDocPagoModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoCredito ", c.CoCredito),
                new Parameter("@CoDocPago ", c.CoDocPago),
                new Parameter("@CoVenta ", c.CoVenta)
            };
            try
            {
                var result = access.ExecuteReader<VentaDocPagoModel>(
                "USP_VENTADOCPAGO_EXIST"
                , ref parm
                ).FirstOrDefault();
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public VentaDocPagoData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Urbano);
        }
        public void Dispose() => access.Dispose();
    }
}