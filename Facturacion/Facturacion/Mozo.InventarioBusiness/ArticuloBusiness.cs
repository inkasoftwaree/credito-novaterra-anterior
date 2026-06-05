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
    public class ArticuloBusiness : IDisposable
    {
        ArticuloData data;
        public int Insert(ArticuloModel c) => data.Insert(c);

        public int Update(ArticuloModel c) => data.Update(c);

        public int UpdateState(ArticuloModel c) => data.UpdateState(c);

        public int Delete(ArticuloModel c) => data.Delete(c);

        public IEnumerable<ArticuloModel> GetAll(ArticuloModel c) => data.GetAll(c);

        public ArticuloModel GetById(ArticuloModel? c) => data.GetById(c);
        public int UpdatePrecioCompra(ArticuloModel c) => data.UpdatePrecioCompra(c);

        public int UpdatePrecioVenta(ArticuloModel c) => data.UpdatePrecioVenta(c);

        public IEnumerable<ArticuloModel> GetAllByCompra(ArticuloModel c) => data.GetAllByCompra(c);

        public IEnumerable<ArticuloModel> GetAllByVenta(ArticuloModel c) => data.GetAllByVenta(c);
        public ArticuloBusiness()
        {
            data = new ArticuloData();
        }
        public void Dispose() => data.Dispose();

    }
}