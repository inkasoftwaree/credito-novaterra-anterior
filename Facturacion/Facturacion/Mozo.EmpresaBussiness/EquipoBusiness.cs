using Mozo.EmpresaData;
using Mozo.Model.Empresa;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	14/11/2022	Created
///</history>
namespace Mozo.EmpresaBusiness
{
    public class EquipoBusiness : IDisposable
    {
        EquipoData data;
        public int Insert(EquipoModel c) => data.Insert(c);
        public int Update(EquipoModel c) => data.Update(c);
        public int UpdateState(EquipoModel c) => data.UpdateState(c);
        public int Delete(EquipoModel c) => data.Delete(c);
        public IEnumerable<EquipoModel> GetAll(EquipoModel c) => data.GetAll(c);
        public EquipoModel GetById(EquipoModel c) => data.GetById(c);
        public EquipoBusiness()
        {
            data = new EquipoData();
        }
        public void Dispose() => data.Dispose();
    }
}