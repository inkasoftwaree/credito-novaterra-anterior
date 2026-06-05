using Mozo.CreditoData.Reporte;
using Mozo.Model.Urbano;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	05/02/2022	Created
///</history>
namespace Mozo.CreditoBusiness.Reporte
{
    public class CuotaProcesoBusiness : IDisposable
    {
        CuotaProcesoData data;
        public CuotaProcesoBusiness()
        {
            data = new CuotaProcesoData();
        }
        public void Dispose() => data.Dispose();

        public CuotaProcesoModel? GetById(CuotaProcesoModel? c) => data.GetById(c);

    }
}