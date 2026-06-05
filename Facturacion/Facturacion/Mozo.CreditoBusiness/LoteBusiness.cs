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
    public class LoteBusiness : IDisposable
    {
        LoteData data;

        public IEnumerable<LoteModel> GetAll(LoteModel c) => data.GetAll(c);
        public IEnumerable<LoteModel> GetAllActive(LoteModel c) => data.GetAllActive(c);
        public IEnumerable<LoteModel> GetAllByManzanaActive(LoteModel c) => data.GetAllByManzanaActive(c);
        public IEnumerable<LoteModel> GetAllByManzanaActiveUnUse(LoteModel c) => data.GetAllByManzanaActiveUnUse(c);
        public LoteModel GetById(LoteModel c) => data.GetById(c);
        public LoteModel Exist(LoteModel c) => data.Exist(c);
        public int Insert(LoteModel c) => data.Insert(c);
        public int Delete(LoteModel c) => data.Delete(c);
        public int Update(LoteModel c) => data.Update(c);

        public int UpdateBloquea(LoteModel c) => data.UpdateBloquea(c);
        public int UpdateImport(LoteModel c) => data.UpdateImport(c);
        public int UpdateState(LoteModel c) => data.UpdateState(c);

        public LoteBusiness()
        {
            data = new LoteData();
        }
        public void Dispose() => data.Dispose();
    }
}