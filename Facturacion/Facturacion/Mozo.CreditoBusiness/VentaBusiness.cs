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
    public class VentaBusiness : IDisposable
    {
        VentaData data;
        public int Insert(VentaModel c) => data.Insert(c);
        public int Update(VentaModel c) => data.Update(c);
        public int UpdateState(VentaModel c) => data.UpdateState(c);
        public int DeleteById(VentaModel c) => data.DeleteById(c);
        public int UpdateMonto(VentaModel c) => data.UpdateMonto(c);

        public int UpdateNotaCredito(VentaModel c) => data.UpdateNotaCredito(c);
        public int UpdateVentaReemplazo(VentaModel c) => data.UpdateVentaReemplazo(c);

        public VentaModel GetById(VentaModel? c) => data.GetById(c);
        public CreditoModel GetByUnique(VentaModel c) => data.GetByUnique(c);
        public IEnumerable<VentaModel> GetAllByCuota(VentaModel c) => data.GetAllByCuota(c);

        public IEnumerable<VentaModel> GetAllByCredito(VentaModel c) => data.GetAllByCredito(c);
        public IEnumerable<VentaModel> GetAllSinUsoByCredito(VentaModel c) => data.GetAllSinUsoByCredito(c);
        public IEnumerable<VentaModel> GetAllNotaCreditoByCredito(VentaModel c) => data.GetAllNotaCreditoByCredito(c);
        public VentaBusiness()
        {
            data = new VentaData();
        }
        public void Dispose() => data.Dispose();

    }
}