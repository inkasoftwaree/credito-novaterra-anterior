using Mozo.Model.Urbano;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	16/11/2021	Created
///</history>
namespace Mozo.CreditoBusiness.Reporte
{
    public class CreditoBusiness : IDisposable
    {
        CreditoData.Reporte.CreditoData data;

        public CreditoModel? GetById(CreditoModel? c) => data.GetById(c);
        public IEnumerable<CreditoModel> GetAll(CreditoModel? c) => data.GetAll(c);
        public CreditoBusiness()
        {
            data = new CreditoData.Reporte.CreditoData();
        }
        public void Dispose() => data.Dispose();

    }
}