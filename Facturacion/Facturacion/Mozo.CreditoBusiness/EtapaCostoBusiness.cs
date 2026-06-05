using Mozo.CreditoData;
using Mozo.Model.Urbano;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	21/12/2021	Created
///</history>
namespace Mozo.CreditoBusiness
{
    public class EtapaCostoBusiness : IDisposable
    {
        EtapaCostoData data;

        public IEnumerable<EtapaCostoModel> GetAll(EtapaCostoModel c) => data.GetAll(c);
        public IEnumerable<EtapaCostoModel> GetActiveAll(EtapaCostoModel c) => data.GetActiveAll(c);
        public EtapaCostoModel GetById(EtapaCostoModel c) => data.GetById(c);
        public int Insert(EtapaCostoModel c) => data.Insert(c);
        public int Delete(EtapaCostoModel c) => data.Delete(c);
        public int Update(EtapaCostoModel c) => data.Update(c);

        public EtapaCostoBusiness()
        {
            data = new EtapaCostoData();
        }
        public void Dispose() => data.Dispose();
    }
}