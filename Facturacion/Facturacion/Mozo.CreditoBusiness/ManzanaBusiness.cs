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
    public class ManzanaBusiness : IDisposable
    {
        ManzanaData data;

        public IEnumerable<ManzanaModel> GetAll(ManzanaModel c) => data.GetAll(c).OrderBy(x => x.NoManzana);
        public IEnumerable<ManzanaModel> GetAllActive(ManzanaModel c) => data.GetAllActive(c);
        public ManzanaModel GetById(ManzanaModel c) => data.GetById(c);
        public ManzanaModel Exist(ManzanaModel c) => data.Exist(c);
        public int Insert(ManzanaModel c) => data.Insert(c);
        public int Delete(ManzanaModel c) => data.Delete(c);
        public int Update(ManzanaModel c) => data.Update(c);
        public int UpdateState(ManzanaModel c) => data.UpdateState(c);

        public ManzanaBusiness()
        {
            data = new ManzanaData();
        }
        public void Dispose() => data.Dispose();
    }
}