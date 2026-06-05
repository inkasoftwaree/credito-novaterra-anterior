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
    public class ArticuloPrecioBusiness : IDisposable
    {
        ArticuloPrecioData data;
        public int Insert(ArticuloPrecioModel c) => data.Insert(c);
        public int Update(ArticuloPrecioModel c) => data.Update(c);
        public int UpdateState(ArticuloPrecioModel c) => data.UpdateState(c);
        public int Delete(ArticuloPrecioModel c) => data.Delete(c);
        public IEnumerable<ArticuloPrecioModel> GetAll(ArticuloPrecioModel c) => data.GetAll(c);
        public ArticuloPrecioModel GetById(ArticuloPrecioModel c) => data.GetById(c);
        public ArticuloPrecioBusiness()
        {
            data = new ArticuloPrecioData();
        }
        public void Dispose() => data.Dispose();
    }
}