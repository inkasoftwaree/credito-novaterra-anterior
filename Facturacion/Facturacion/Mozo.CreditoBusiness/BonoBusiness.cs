using Mozo.CreditoData;
using Mozo.Model.Urbano;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	30/06/2022	Created
///</history>
namespace Mozo.CreditoBusiness
{
    public class BonoBusiness : IDisposable
    {
        BonoData data;

        public IEnumerable<BonoModel> GetAll(BonoModel c) => data.GetAll(c);
        public IEnumerable<BonoModel> GetActiveAll(BonoModel c) => data.GetActiveAll(c);

        public BonoModel GetById(BonoModel c) => data.GetById(c);

        public int Insert(BonoModel c) => data.Insert(c);

        public int Delete(BonoModel c) => data.Delete(c);

        public int Update(BonoModel c) => data.Update(c);
        public int UpdateState(BonoModel c) => data.UpdateState(c);

        public BonoBusiness()
        {
            data = new BonoData();
        }
        public void Dispose() => data.Dispose();

    }
}