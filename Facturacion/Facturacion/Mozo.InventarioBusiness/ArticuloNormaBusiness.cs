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
    public class ArticuloNormaBusiness : IDisposable
    {
        ArticuloNormaData data;
        public int Insert(ArticuloNormaModel c) => data.Insert(c);
        public int Update(ArticuloNormaModel c) => data.Update(c);
        public int UpdateGeneral(ArticuloNormaModel c) => data.UpdateGeneral(c);
        public int UpdateState(ArticuloNormaModel c) => data.UpdateState(c);
        public int Delete(ArticuloNormaModel c) => data.Delete(c);
        public IEnumerable<ArticuloNormaModel> GetAll(ArticuloNormaModel c) => data.GetAll(c);
        public IEnumerable<ArticuloNormaModel> GetAllActivo(ArticuloNormaModel c) => data.GetAllActivo(c);
        public ArticuloNormaModel GetById(ArticuloNormaModel c) => data.GetById(c);
        public ArticuloNormaBusiness()
        {
            data = new ArticuloNormaData();
        }
        public void Dispose() => data.Dispose();
    }
}