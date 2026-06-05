using Mozo.EmpresaData;
using Mozo.Model.Empresa;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	14/11/2022	Created
///</history>
namespace Mozo.EmpresaBusiness
{
    public class PreguntaBusiness : IDisposable
    {
        PreguntaData data;
        public int Insert(PreguntaModel c) => data.Insert(c);
        public int Update(PreguntaModel c) => data.Update(c);
        public int UpdateState(PreguntaModel c) => data.UpdateState(c);
        public int Delete(PreguntaModel c) => data.Delete(c);
        public IEnumerable<PreguntaModel> GetAll(PreguntaModel c) => data.GetAll(c);
        public PreguntaModel GetById(PreguntaModel c) => data.GetById(c);
        public PreguntaBusiness()
        {
            data = new PreguntaData();
        }
        public void Dispose() => data.Dispose();

    }
}