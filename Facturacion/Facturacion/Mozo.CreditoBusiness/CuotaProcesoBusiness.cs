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
    public class CuotaProcesoBusiness : IDisposable
    {
        CuotaProcesoData data;
        public CuotaProcesoBusiness()
        {
            data = new CuotaProcesoData();
        }
        public void Dispose() => data.Dispose();

        public IEnumerable<CuotaProcesoModel> GetAll(CuotaProcesoModel? c) => data.GetAll(c);
        public CuotaProcesoModel? GetById(CuotaProcesoModel? c) => data.GetById(c);

        //public CuotaProcesoModel? QtDocPago(CuotaProcesoModel? c) => data.QtDocPago(c);
        public int Insert(CuotaProcesoModel? c) => data.Insert(c);
        public int Delete(CuotaProcesoModel? c) => data.Delete(c);
        public int Update(CuotaProcesoModel? c) => data.Update(c);

    }
}