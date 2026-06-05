using Mozo.CreditoData.Reporte;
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
    public class LoteBusiness : IDisposable
    {
        LoteData data;

        public IEnumerable<LoteModel> GetAll(LoteModel c) => data.GetAll(c);

        public LoteBusiness()
        {
            data = new LoteData();
        }
        public void Dispose() => data.Dispose();
    }
}