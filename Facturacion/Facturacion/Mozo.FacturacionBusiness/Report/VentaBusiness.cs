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
namespace Mozo.FacturacionBusiness.Report
{
    public class VentaBusiness : IDisposable
    {
        VentaData data;
        public IEnumerable<VentaModel> GetAll(VentaModel c) => data.GetAll(c);
        public VentaModel GetById(VentaModel c) => data.GetById(c);
        public VentaBusiness()
        {
            data = new VentaData();
        }
        public void Dispose() => data.Dispose();
    }
}