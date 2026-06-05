using Mozo.CreditoData;
using Mozo.Model.Urbano;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	16/11/2021	Created
///</history>
namespace Mozo.CreditoBusiness
{
    public class ProyectoBusiness : IDisposable
    {
        ProyectoData data;

        public IEnumerable<ProyectoModel> GetAll(ProyectoModel c) => data.GetAll(c);
        public IEnumerable<ProyectoModel> GetAllActive(ProyectoModel c) => data.GetAllActive(c);
        public ProyectoModel GetById(ProyectoModel c) => data.GetById(c);
        public int Insert(ProyectoModel c) => data.Insert(c);
        public int Delete(ProyectoModel? c) => data.Delete(c);
        public int Update(ProyectoModel c) => data.Update(c);
        public int UpdateFile(ProyectoModel c) => data.UpdateFile(c);
        public int UpdateState(ProyectoModel c) => data.UpdateState(c);
        public ProyectoBusiness()
        {
            data = new ProyectoData();
        }
        public void Dispose() => data.Dispose();
    }
}