using Mozo.MaestroData;
using Mozo.Model.Maestro;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	06/10/2022	Created
///</history>
namespace Mozo.MaestroBusiness
{
    public class PersonaDescendienteBusiness : IDisposable
    {
        PersonaDescendienteData data;
        public PersonaDescendienteBusiness()
        {
            data = new PersonaDescendienteData();
        }
        public void Dispose() => data.Dispose();
        public IEnumerable<PersonaDescendienteModel> GetAll(PersonaDescendienteModel c) => data.GetAll(c);
        public PersonaDescendienteModel GetById(PersonaDescendienteModel c) => data.GetById(c);
        public int Insert(PersonaDescendienteModel c) => data.Insert(c);
        public int Delete(PersonaDescendienteModel c) => data.Delete(c);
        public int Update(PersonaDescendienteModel c) => data.Update(c);

    }
}