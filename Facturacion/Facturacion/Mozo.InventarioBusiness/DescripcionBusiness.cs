using Mozo.InventarioData;
using Mozo.Model.Inventario;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	14/11/2022	Created
///</history>
namespace Mozo.InventarioBusiness
{
    public class DescripcionBusiness : IDisposable
    {
        DescripcionData data;
        public int Insert(DescripcionModel c) => data.Insert(c);
        public int Update(DescripcionModel c) => data.Update(c);
        public int Delete(DescripcionModel c) => data.Delete(c);
        public IEnumerable<DescripcionModel> GetAll(DescripcionModel c) => data.GetAll(c);
        public DescripcionModel GetById(DescripcionModel c) => data.GetById(c);
        public DescripcionModel GetOrdenNext(DescripcionModel c) => data.GetOrdenNext(c);
        public int UpdateState(DescripcionModel c) => data.UpdateState(c);
        public IEnumerable<DescripcionModel> GetAllActive(DescripcionModel c) => data.GetAllActive(c);
        public DescripcionBusiness()
        {
            data = new DescripcionData();
        }
        public void Dispose() => data.Dispose();
    }
}