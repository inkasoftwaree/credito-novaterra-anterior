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
    public class ArticuloImagenBusiness : IDisposable
    {
        ArticuloImagenData data;
        public int Insert(ArticuloImagenModel c) => data.Insert(c);
        public int Update(ArticuloImagenModel c) => data.Update(c);
        public int Delete(ArticuloImagenModel c) => data.Delete(c);
        public IEnumerable<ArticuloImagenModel> GetAll(ArticuloImagenModel c) => data.GetAll(c);
        public ArticuloImagenModel GetById(ArticuloImagenModel c) => data.GetById(c);
        public int UpdateState(ArticuloImagenModel c) => data.UpdateState(c);
        public IEnumerable<ArticuloImagenModel> GetAllActive(ArticuloImagenModel c) => data.GetAllActive(c);
        public int UpdateArchivo(ArticuloImagenModel c) => data.UpdateArchivo(c);

        public ArticuloImagenBusiness()
        {
            data = new ArticuloImagenData();
        }
        public void Dispose() => data.Dispose();

    }
}