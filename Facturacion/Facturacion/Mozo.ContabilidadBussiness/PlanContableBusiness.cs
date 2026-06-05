using Mozo.ContabilidadData;
using Mozo.Model.Contabilidad;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	14/11/2022	Created
///</history>
namespace Mozo.ContabilidadBusiness
{
    public class PlanContableBusiness : IDisposable
    {
        PlanContableData data;
        public int Insert(PlanContableModel c) => data.Insert(c);
        public int Update(PlanContableModel c) => data.Update(c);

        public int UpdateState(PlanContableModel c) => data.UpdateState(c);
        public int Delete(PlanContableModel c) => data.Delete(c);

        public IEnumerable<PlanContableModel> GetAll(PlanContableModel c) => data.GetAll(c);

        public IEnumerable<PlanContableModel> GetAllActive(PlanContableModel c) => data.GetAllActive(c);

        public PlanContableModel GetById(PlanContableModel c) => data.GetById(c);


        public PlanContableBusiness()
        {
            data = new PlanContableData();
        }
        public void Dispose() => data.Dispose();
    }
}