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
    public class CreditoBusiness : IDisposable
    {
        CreditoData.CreditoData data;

        public IEnumerable<CreditoModel> GetAll(CreditoModel c) => data.GetAll(c);
        public IEnumerable<CreditoModel> GetPagoAll(CreditoModel c) => data.GetPagoAll(c);
        public CreditoModel? GetById(CreditoModel? c, bool flCuotaProceso = false)
        {
            CreditoModel? model = data.GetById(c);
            if (model != null)
            {
                if (flCuotaProceso)
                {
                    CuotaProcesoBusiness bCuotaProceso = new();
                    //model.CuotaProceso = bCuotaProceso.GetById(new CuotaProcesoModel() {CoEmpresa= model.CoEmpresa, CoCuotaProceso=model.CoCuotaProceso });           
                    model.CuotaProcesoLst = bCuotaProceso.GetAll(new CuotaProcesoModel() { CoEmpresa = model.CoEmpresa, CoCredito = model.CoCredito }).ToList();
                    model.CuotaProceso = model.CuotaProcesoLst.Find(x => x.CoCuotaProceso == model.CoCuotaProceso);
                }
            }

            return model;
        }
        public int Insert(CreditoModel c) => data.Insert(c);
        public int Delete(CreditoModel c) => data.Delete(c);
        public int UpdateState(CreditoModel c) => data.UpdateState(c);
        public int Update(CreditoModel c) => data.Update(c);
        public int UpdateCliente(CreditoModel c) => data.UpdateCliente(c);
        public CreditoModel QtPeriodo(CreditoModel c) => data.QtPeriodo(c);
        public CreditoBusiness()
        {
            data = new CreditoData.CreditoData();
        }
        public void Dispose() => data.Dispose();

    }
}