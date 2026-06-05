using Mozo.EmpresaData;
using Mozo.Model.Empresa;

namespace Mozo.EmpresaBusiness
{

    public class LocalBusiness : IDisposable
    {
        LocalData data;
        public int Insert(LocalModel c) => data.Insert(c);
        public int Update(LocalModel c) => data.Update(c);
        public int UpdateState(LocalModel c) => data.UpdateState(c);
        public int Delete(LocalModel c) => data.Delete(c);
        public IEnumerable<LocalModel> GetAll(LocalModel c) => data.GetAll(c);
        public IEnumerable<LocalModel> GetAllActivo(LocalModel c) => data.GetAllActivo(c);

        public LocalModel GetById(LocalModel c) => data.GetById(c);
        public LocalBusiness()
        {
            data = new LocalData();
        }
        public void Dispose() => data.Dispose();

    }
}
