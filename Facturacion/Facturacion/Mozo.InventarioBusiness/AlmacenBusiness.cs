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
    public class AlmacenBusiness : IDisposable
    {
        AlmacenData data;
        public int Insert(AlmacenModel c) => data.Insert(c);
        public int Update(AlmacenModel c) => data.Update(c);

        public int Delete(AlmacenModel c) => data.Delete(c);
        public IEnumerable<AlmacenModel> GetAll(AlmacenModel c) => data.GetAll(c);
        public AlmacenModel GetById(AlmacenModel c) => data.GetById(c);
        public int UpdateState(AlmacenModel c) => data.UpdateState(c);

        public IEnumerable<AlmacenModel> GetAllActive(AlmacenModel c) => data.GetAllActive(c);
        public IEnumerable<AlmacenModel> GetAllActiveByLocal(AlmacenModel c) => data.GetAllActiveByLocal(c);
        public AlmacenBusiness()
        {
            data = new AlmacenData();
        }
        public void Dispose() => data.Dispose();
    }
}