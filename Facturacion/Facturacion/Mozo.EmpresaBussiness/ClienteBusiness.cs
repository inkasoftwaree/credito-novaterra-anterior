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
    public class ClienteBusiness : IDisposable
    {
        ClienteData data;
        public int Insert(ClienteModel c) => data.Insert(c);

        public int Update(ClienteModel c) => data.Update(c);
        public int Delete(ClienteModel c) => data.Delete(c);
        public IEnumerable<ClienteModel> GetAll(ClienteModel c) => data.GetAll(c);
        public ClienteModel GetById(ClienteModel c) => data.GetById(c);
        public int UpdateArchivo(ClienteModel c) => data.UpdateArchivo(c);
        public int UpdateState(ClienteModel c) => data.UpdateState(c);

        public ArchivoModel GetByIdArchivo(ClienteModel c) => data.GetByIdArchivo(c);

        public ClienteBusiness()
        {
            data = new ClienteData();
        }
        public void Dispose() => data.Dispose();

    }
}