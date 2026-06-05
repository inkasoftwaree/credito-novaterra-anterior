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
    public class ArticuloDescripcionBusiness : IDisposable
    {
        ArticuloDescripcionData data;
        public int Insert(ArticuloDescripcionModel c) => data.Insert(c);

        public int Update(ArticuloDescripcionModel c) => data.Update(c);
        public int Delete(ArticuloDescripcionModel c) => data.Delete(c);

        public IEnumerable<ArticuloDescripcionModel> GetAll(ArticuloDescripcionModel c) => data.GetAll(c);
        public IEnumerable<ArticuloDescripcionModel> GetAllActive(ArticuloDescripcionModel c) => data.GetAllActive(c);
        public int UpdateState(ArticuloDescripcionModel c) => data.UpdateState(c);

        public ArticuloDescripcionModel GetById(ArticuloDescripcionModel c) => data.GetById(c);
        public ArticuloDescripcionBusiness()
        {
            data = new ArticuloDescripcionData();
        }
        public void Dispose() => data.Dispose();
    }
}