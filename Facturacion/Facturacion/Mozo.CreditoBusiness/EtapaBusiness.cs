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
    public class EtapaBusiness : IDisposable
    {
        EtapaData data;

        public IEnumerable<EtapaModel> GetAll(EtapaModel c) => data.GetAll(c);
        public IEnumerable<EtapaModel> GetAllActive(EtapaModel c) => data.GetAllActive(c);
        public EtapaModel GetById(EtapaModel c) => data.GetById(c);
        public int Insert(EtapaModel c) => data.Insert(c);
        public int Delete(EtapaModel c) => data.Delete(c);
        public int Update(EtapaModel c) => data.Update(c);
        public int UpdateState(EtapaModel c) => data.UpdateState(c);


        public EtapaBusiness()
        {
            data = new EtapaData();
        }
        public void Dispose() => data.Dispose();


    }
}