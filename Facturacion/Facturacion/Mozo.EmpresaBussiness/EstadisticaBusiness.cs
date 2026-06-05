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
    public class EstadisticaBusiness : IDisposable
    {
        EstadisticaData data;
        public int Insert(EstadisticaModel c) => data.Insert(c);
        public int Update(EstadisticaModel c) => data.Update(c);
        public int UpdateState(EstadisticaModel c) => data.UpdateState(c);
        public int Delete(EstadisticaModel c) => data.Delete(c);
        public IEnumerable<EstadisticaModel> GetAll(EstadisticaModel c) => data.GetAll(c);
        public EstadisticaModel GetById(EstadisticaModel c) => data.GetById(c);
        public EstadisticaBusiness()
        {
            data = new EstadisticaData();
        }
        public void Dispose() => data.Dispose();
    }
}