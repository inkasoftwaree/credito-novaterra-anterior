using Mozo.CreditoData.Reporte.CreditoAbogado;
using Mozo.Model.Urbano;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	16/11/2021	Created
///</history>
namespace Mozo.CreditoBusiness.Reporte.CreditoAbogado
{
    public class DocPagoBusiness : IDisposable
    {
        DocPagoData data;

        public IEnumerable<CreditoModel>? GetAll(CreditoModel? c) => data.GetAll(c);
        public DocPagoBusiness()
        {
            data = new DocPagoData();
        }
        public void Dispose() => data.Dispose();

    }
}