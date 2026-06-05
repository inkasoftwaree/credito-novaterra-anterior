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
    public class DescripcionGrupoBusiness : IDisposable
    {
        DescripcionGrupoData data;
        public int Insert(DescripcionGrupoModel c) => data.Insert(c);
        public int Update(DescripcionGrupoModel c) => data.Update(c);
        public int Delete(DescripcionGrupoModel c) => data.Delete(c);
        public IEnumerable<DescripcionGrupoModel> GetAll(DescripcionGrupoModel c) => data.GetAll(c);
        public DescripcionGrupoModel GetById(DescripcionGrupoModel c) => data.GetById(c);
        public DescripcionGrupoModel GetOrdenNext(DescripcionGrupoModel c) => data.GetOrdenNext(c);
        public int UpdateState(DescripcionGrupoModel c) => data.UpdateState(c);
        public IEnumerable<DescripcionGrupoModel> GetAllActive(DescripcionGrupoModel c) => data.GetAllActive(c);
        public DescripcionGrupoBusiness()
        {
            data = new DescripcionGrupoData();
        }
        public void Dispose() => data.Dispose();
    }
}