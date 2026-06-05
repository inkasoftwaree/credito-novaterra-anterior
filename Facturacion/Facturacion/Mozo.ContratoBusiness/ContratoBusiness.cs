using Mozo.Model.Rrhh;
using Mozo.RrhhData;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	16/05/2023	Created
///</history>
namespace Mozo.Mozo.RrhhBusiness
{
    public class ContratoBusiness : IDisposable
    {
        ContratoData data;

        public IEnumerable<ContratoModel> GetAll(ContratoModel c) => data.GetAll(c);
        public ContratoModel GetById(ContratoModel c) => data.GetById(c);
        public ContratoModel GetByPersona(ContratoModel c) => data.GetByPersona(c);
        public int Insert(ContratoModel c) => data.Insert(c);
        public int Delete(ContratoModel c) => data.Delete(c);
        public int Update(ContratoModel c) => data.Update(c);

        public int UpdateState(ContratoModel c) => data.UpdateState(c);
        public ContratoBusiness()
        {
            data = new ContratoData();
        }
        public void Dispose() => data.Dispose();


    }
}