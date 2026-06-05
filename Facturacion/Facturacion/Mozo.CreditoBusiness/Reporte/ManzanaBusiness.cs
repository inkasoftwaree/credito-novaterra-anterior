using Mozo.CreditoData.Reporte;
using Mozo.Model.Urbano;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	21/12/2021	Created
///</history>
namespace Mozo.CreditoBusiness.Reporte
{
    public class ManzanaBusiness : IDisposable
    {
        ManzanaData data;

        public IEnumerable<ManzanaModel> GetAll(ManzanaModel c) => data.GetAll(c).OrderBy(x => x.NoManzana);

        public ManzanaBusiness()
        {
            data = new ManzanaData();
        }
        public void Dispose() => data.Dispose();
    }
}