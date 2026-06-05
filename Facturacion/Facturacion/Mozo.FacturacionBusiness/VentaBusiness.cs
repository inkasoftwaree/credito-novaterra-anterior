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
    public class VentaBusiness : IDisposable
    {
        VentaData data;
        public int Insert(VentaModel c) => data.Insert(c);
        public int Update(VentaModel c) => data.Update(c);

        public int UpdateState(VentaModel c) => data.UpdateState(c);
        public int Delete(VentaModel c) => data.Delete(c);
        public IEnumerable<VentaModel> GetAll(VentaModel c) => data.GetAll(c);
        public VentaModel GetById(VentaModel c) => data.GetById(c);

        public VentaBusiness()
        {
            data = new VentaData();
        }
        public void Dispose() => data.Dispose();

    }
}