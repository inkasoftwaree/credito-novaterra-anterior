using Mozo.CreditoData.Reporte;
using Mozo.Model.Urbano;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	16/11/2021	Created
///</history>
namespace Mozo.CreditoBusiness.Reporte
{
    public class CuotaBusiness : IDisposable
    {
        CuotaData data;

        public IEnumerable<CuotaModel>? GetAllByCuotaProceso(CuotaModel? c) => data.GetAllByCuotaProceso(c);
        public IEnumerable<CuotaModel>? GetAll(CuotaModel? c) => data.GetAll(c);

        public IEnumerable<CuotaModel>? VentaGetAll(CuotaModel? c) => data.VentaGetAll(c);

        public IEnumerable<CuotaModel>? DocPagoGetAll(CuotaModel? c) => data.DocPagoGetAll(c);
        public CuotaBusiness()
        {
            data = new CuotaData();
        }
        public void Dispose() => data.Dispose();

    }
}