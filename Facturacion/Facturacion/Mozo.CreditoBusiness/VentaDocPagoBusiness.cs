using Mozo.CreditoData;
using Mozo.Model.Urbano;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	05/02/2022	Created
///</history>
namespace Mozo.CreditoBusiness
{
    public class VentaDocPagoBusiness : IDisposable
    {
        VentaDocPagoData data;

        public int Insert(VentaDocPagoModel c) => data.Insert(c);
        public int Delete(VentaDocPagoModel c) => data.Delete(c);
        public VentaDocPagoModel GetById(VentaDocPagoModel c) => data.GetById(c);

        public VentaDocPagoModel Exist(VentaDocPagoModel c) => data.Exist(c);
        public VentaDocPagoBusiness()
        {
            data = new VentaDocPagoData();
        }
        public void Dispose() => data.Dispose();

    }
}