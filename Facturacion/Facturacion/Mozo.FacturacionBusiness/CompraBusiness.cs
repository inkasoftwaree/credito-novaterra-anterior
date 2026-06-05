using Mozo.FacturacionData;
using Mozo.Model.Facturacion;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	14/11/2022	Created
///</history>
namespace Mozo.FacturacionBusiness
{
    public class CompraBusiness : IDisposable
    {
        CompraData data;
        public int Insert(CompraModel c) => data.Insert(c);
        public int Update(CompraModel c) => data.Update(c);
        public int Delete(CompraModel c) => data.Delete(c);
        public IEnumerable<CompraModel> GetAll(CompraModel c) => data.GetAll(c);
        public CompraModel GetById(CompraModel c) => data.GetById(c);
        public CompraBusiness()
        {
            data = new CompraData();
        }
        public void Dispose() => data.Dispose();

    }
}