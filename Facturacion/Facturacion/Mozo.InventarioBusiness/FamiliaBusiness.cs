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
    public class FamiliaBusiness : IDisposable
    {
        FamiliaData data;
        public int Insert(FamiliaModel c) => data.Insert(c);
        public int Update(FamiliaModel c) => data.Update(c);
        public int UpdateGeneral(FamiliaModel c) => data.UpdateGeneral(c);
        public int UpdateState(FamiliaModel c) => data.UpdateState(c);
        public int Delete(FamiliaModel c) => data.Delete(c);
        public IEnumerable<FamiliaModel> GetAll(FamiliaModel c) => data.GetAll(c);
        public IEnumerable<FamiliaModel> GetAllActivo(FamiliaModel c) => data.GetAllActivo(c);
        public FamiliaModel GetById(FamiliaModel c) => data.GetById(c);
        public FamiliaBusiness()
        {
            data = new FamiliaData();
        }
        public void Dispose() => data.Dispose();
    }
}