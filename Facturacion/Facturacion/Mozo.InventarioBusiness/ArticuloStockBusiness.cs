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
    public class ArticuloStockBusiness : IDisposable
    {
        ArticuloStockData data;
        public int Insert(ArticuloStockModel c) => data.Insert(c);
        public int Update(ArticuloStockModel c) => data.Update(c);
        public int Delete(ArticuloStockModel c) => data.Delete(c);
        public IEnumerable<ArticuloStockModel> GetAll(ArticuloStockModel c) => data.GetAll(c);
        public IEnumerable<ArticuloStockModel> GetAllActive(ArticuloStockModel c) => data.GetAllActive(c);
        public ArticuloStockModel GetById(ArticuloStockModel c) => data.GetById(c);
        public ArticuloStockBusiness()
        {
            data = new ArticuloStockData();
        }
        public void Dispose() => data.Dispose();
    }
}