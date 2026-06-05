using Mozo.MaestroData;
using Mozo.Model.Maestro;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	14/11/2022	Created
///</history>
namespace Mozo.MaestroBusiness;
public class PersonaBusiness : IDisposable
{
    PersonaData data;
    public int Insert(PersonaModel c) => data.Insert(c);
    public int Update(PersonaModel c) => data.Update(c);
    public int UpdateState(PersonaModel c) => data.UpdateState(c);
    public int Delete(PersonaModel c) => data.Delete(c);
    public IEnumerable<PersonaModel> GetAll(PersonaModel c) => data.GetAll(c);
    public PersonaModel GetById(PersonaModel c) => data.GetById(c);
    public PersonaModel GetRepeat(PersonaModel c) => data.GetRepeat(c);
    public IEnumerable<PersonaModel> GetAllActivo(PersonaModel c) => data.GetAllActivo(c);
    public int UpdateArchivo(PersonaModel c) => data.UpdateArchivo(c);
    public PersonaBusiness()
    {
        data = new PersonaData();
    }
    public void Dispose() => data.Dispose();

}