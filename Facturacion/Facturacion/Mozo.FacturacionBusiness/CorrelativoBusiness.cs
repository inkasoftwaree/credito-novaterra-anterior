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
    public class CorrelativoBusiness : IDisposable
    {
        CorrelativoData data;
        public int Insert(CorrelativoModel c) => data.Insert(c);
        public int Update(CorrelativoModel c) => data.Update(c);
        public int UpdateState(CorrelativoModel c) => data.UpdateState(c);

        public int SetDefault(CorrelativoModel c) => data.SetDefault(c);
        public int Delete(CorrelativoModel c) => data.Delete(c);
        public IEnumerable<CorrelativoModel> GetAll(CorrelativoModel c) => data.GetAll(c);
        public IEnumerable<CorrelativoModel> GetByLocalAndDocumento(CorrelativoModel c) => data.GetByLocalAndDocumento(c);
        public CorrelativoModel GetById(CorrelativoModel c) => data.GetById(c);
        public CorrelativoBusiness()
        {
            data = new CorrelativoData();
        }
        public void Dispose() => data.Dispose();

    }
}