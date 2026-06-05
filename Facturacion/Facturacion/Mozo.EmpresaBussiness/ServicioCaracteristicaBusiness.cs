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
    public class ServicioCaracteristicaBusiness : IDisposable
    {
        ServicioCaracteristicaData data;
        public int Insert(ServicioCaracteristicaModel c) => data.Insert(c);
        public int Update(ServicioCaracteristicaModel c) => data.Update(c);
        public int UpdateArchivo(ServicioCaracteristicaModel c) => data.UpdateArchivo(c);
        public int UpdateState(ServicioCaracteristicaModel c) => data.UpdateState(c);
        public int Delete(ServicioCaracteristicaModel c) => data.Delete(c);

        public IEnumerable<ServicioCaracteristicaModel> GetAll(ServicioCaracteristicaModel c) => data.GetAll(c);
        public ServicioCaracteristicaModel GetById(ServicioCaracteristicaModel c) => data.GetById(c);

        public ServicioCaracteristicaBusiness()
        {
            data = new ServicioCaracteristicaData();
        }
        public void Dispose() => data.Dispose();

    }
}