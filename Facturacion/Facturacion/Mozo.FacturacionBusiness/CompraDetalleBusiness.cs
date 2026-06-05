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
    public class CompraDetalleBusiness : IDisposable
    {
        CompraDetalleData data;
        public int Insert(CompraDetalleModel c) => data.Insert(c);
        public int Update(CompraDetalleModel c) => data.Update(c);
        public int UpdateState(CompraDetalleModel c) => data.UpdateState(c);
        public int Delete(CompraDetalleModel c) => data.Delete(c);
        public IEnumerable<CompraDetalleModel> GetAll(CompraDetalleModel c) => data.GetAll(c);
        public CompraDetalleModel GetById(CompraDetalleModel c) => data.GetById(c);
        public CompraDetalleBusiness()
        {
            data = new CompraDetalleData();
        }
        public void Dispose() => data.Dispose();
    }
}