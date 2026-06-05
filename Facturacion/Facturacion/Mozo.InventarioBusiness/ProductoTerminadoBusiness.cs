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
    public class ProductoTerminadoBusiness : IDisposable
    {
        ProductoTerminadoData data;
        public int Insert(ProductoTerminadoModel c) => data.Insert(c);
        public int Update(ProductoTerminadoModel c) => data.Update(c);
        public int Delete(ProductoTerminadoModel c) => data.Delete(c);
        public IEnumerable<ProductoTerminadoModel> GetAll(ProductoTerminadoModel c) => data.GetAll(c);
        public ProductoTerminadoModel GetById(ProductoTerminadoModel c) => data.GetById(c);
        public ProductoTerminadoBusiness()
        {
            data = new ProductoTerminadoData();
        }
        public void Dispose() => data.Dispose();
    }
}