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
    public class VentaDetalleBusiness : IDisposable
    {
        VentaDetalleData data;
        public int Insert(VentaDetalleModel c) => data.Insert(c);
        public int Update(VentaDetalleModel c) => data.Update(c);
        public int UpdateState(VentaDetalleModel c) => data.UpdateState(c);
        public int Delete(VentaDetalleModel c) => data.Delete(c);
        public IEnumerable<VentaDetalleModel> GetAll(VentaDetalleModel c) => data.GetAll(c);
        public VentaDetalleModel GetById(VentaDetalleModel c) => data.GetById(c);
        public VentaDetalleBusiness()
        {
            data = new VentaDetalleData();
        }
        public void Dispose() => data.Dispose();

    }
}