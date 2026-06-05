using Mozo.CreditoData;
using Mozo.Model.Urbano;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	16/11/2021	Created
///</history>
namespace Mozo.CreditoBusiness
{
    public class ComisionBusiness : IDisposable
    {
        ComisionData data;

        public IEnumerable<ComisionModel> GetAll(ComisionModel c) => data.GetAll(c);
        public ComisionModel GetById(ComisionModel c) => data.GetById(c);
        public int Insert(ComisionModel c) => data.Insert(c);
        public int Delete(ComisionModel c) => data.Delete(c);
        public int Update(ComisionModel c) => data.Update(c);

        public int UpdateState(ComisionModel c) => data.UpdateState(c);
        public ComisionBusiness()
        {
            data = new ComisionData();
        }
        public void Dispose() => data.Dispose();


    }
}