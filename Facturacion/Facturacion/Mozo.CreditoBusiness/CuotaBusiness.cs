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
    public class CuotaBusiness : IDisposable
    {
        CuotaData data;
        public int InsertTipo1(CuotaModel c) => data.InsertTipo1(c);
        public int InsertTipo2(CuotaModel c) => data.InsertTipo2(c);
        public int InsertTipo3(CuotaModel c) => data.InsertTipo3(c);
        public int InsertTipo4(CuotaModel c) => data.InsertTipo4(c);
        public int UpdateTipo1(CuotaModel c) => data.UpdateTipo1(c);
        public int UpdateTipo2(CuotaModel c) => data.UpdateTipo2(c);
        public int UpdateTipo3(CuotaModel c) => data.UpdateTipo3(c);
        public int UpdateTipo4(CuotaModel c) => data.UpdateTipo4(c);
        public int UpdateTipo5(CuotaModel c) => data.UpdateTipo5(c);

        public int UpdateTipo4Cronograma(CuotaModel c) => data.UpdateTipo4Cronograma(c);

        public int Verify(CuotaModel c) => data.Verify(c);

        public IEnumerable<CuotaModel> GetAll(CuotaModel c) => data.GetAll(c);
        public CuotaModel GetById(CuotaModel c)
        {
            CuotaVentaBusiness bCuotaVenta = new();
            CuotaModel i = data.GetById(c);



            if (i != null)
            {
                List<CuotaVentaModel> r = bCuotaVenta.GetAllByCuota(new CuotaVentaModel() { CoEmpresa = i.CoEmpresa, CoCuota = i.CoCuota }).ToList();

                i.SsCuotaDebe = (i.SsCuota ?? 0) - r.Sum(x => x.SsMonto);
            }

            return i;
        }
        public int Delete(CuotaModel c) => data.Delete(c);
        public int DeleteTipo5ByCredito(CuotaModel c) => data.DeleteTipo5ByCredito(c);
        public int Cronograma(CuotaModel c) => data.Cronograma(c);
        public int CronogramaUpdate(CuotaModel c) => data.CronogramaUpdate(c);

        public CuotaBusiness()
        {
            data = new CuotaData();
        }
        public void Dispose() => data.Dispose();

    }
}