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
    public class ClaseBusiness : IDisposable
    {
        ClaseData data;
        public int Insert(ClaseModel c) => data.Insert(c);
        public int Update(ClaseModel c) => data.Update(c);
        public int UpdateGeneral(ClaseModel c) => data.UpdateGeneral(c);
        public int UpdateState(ClaseModel c) => data.UpdateState(c);
        public int Delete(ClaseModel c) => data.Delete(c);
        public IEnumerable<ClaseModel> GetAll(ClaseModel c) => data.GetAll(c);
        public IEnumerable<ClaseModel> GetAllActivo(ClaseModel c) => data.GetAllActivo(c);
        public ClaseModel GetById(ClaseModel c) => data.GetById(c);
        public ClaseBusiness()
        {
            data = new ClaseData();
        }
        public void Dispose() => data.Dispose();
    }
}