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
    public class HorarioBusiness : IDisposable
    {
        HorarioData data;
        public int Insert(HorarioModel c) => data.Insert(c);
        public int Update(HorarioModel c) => data.Update(c);
        public int Delete(HorarioModel c) => data.Delete(c);
        public IEnumerable<HorarioModel> GetAll(HorarioModel c) => data.GetAll(c);
        public HorarioModel GetById(HorarioModel c) => data.GetById(c);
        public HorarioBusiness()
        {
            data = new HorarioData();
        }
        public void Dispose() => data.Dispose();
    }
}