using Mozo.EmpresaData;
using Mozo.Model;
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
    public class ServicioBusiness : IDisposable
    {
        ServicioData data;
        public int Insert(ServicioModel c) => data.Insert(c);
        public int Update(ServicioModel c) => data.Update(c);
        public int UpdateArchivo(ServicioModel c) => data.UpdateArchivo(c);
        public int UpdateState(ServicioModel c) => data.UpdateState(c);
        public int Delete(ServicioModel c) => data.Delete(c);
        public IEnumerable<ServicioModel> GetAll(ServicioModel c) => data.GetAll(c);
        public ServicioModel GetById(ServicioModel c) => data.GetById(c);
        public ArchivoModel GetByIdArchivo(ServicioModel c) => data.GetByIdArchivo(c);
        public ServicioBusiness()
        {
            data = new ServicioData();
        }
        public void Dispose() => data.Dispose();



    }

}