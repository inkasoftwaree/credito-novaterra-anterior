using Mozo.CreditoData;
using Mozo.Model.Urbano;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	05/02/2022	Created
///</history>
namespace Mozo.CreditoBusiness
{
    public class CuotaVentaBusiness : IDisposable
    {
        CuotaVentaData data;

        public IEnumerable<CuotaVentaModel> GetAllByCuota(CuotaVentaModel c) => data.GetAllByCuota(c);
        public IEnumerable<CuotaVentaModel> GetAllByVenta(CuotaVentaModel c) => data.GetAllByVenta(c);
        public CuotaVentaModel GetById(CuotaVentaModel c) => data.GetById(c);
        public CuotaVentaModel Exist(CuotaVentaModel c) => data.Exist(c);
        public int Insert(CuotaVentaModel c) => data.Insert(c);
        public int Delete(CuotaVentaModel c) => data.Delete(c);
        public CuotaVentaBusiness()
        {
            data = new CuotaVentaData();
        }
        public void Dispose() => data.Dispose();

    }
}