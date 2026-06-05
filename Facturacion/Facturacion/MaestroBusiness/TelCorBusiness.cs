using Mozo.MaestroData;
using Mozo.Model;

namespace Mozo.MaestroBusiness
{
    public class TelCorBusiness : IDisposable
    {
        TelCorData data;
        public TelCorBusiness()
        {
            data = new TelCorData();
        }
        public void Dispose() => data.Dispose();
        public int Insert(TelCorModel c) => data.Insert(c);
        public int Update(TelCorModel c) => data.Update(c);
        public int Delete(TelCorModel c) => data.Delete(c);
        public IEnumerable<TelCorModel> GetAll(TelCorModel c) => data.GetAll(c);
        public IEnumerable<TelCorModel> GetAllActivo(TelCorModel c) => data.GetAllActivo(c);
        public TelCorModel GetById(TelCorModel c) => data.GetById(c);
    }
}