using Mozo.MaestroData.Reporte;
using Mozo.Model.Maestro;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	14/11/2022	Created
///</history>
namespace Mozo.MaestroBusiness.Reporte;
public class PersonaBusiness : IDisposable
{
    PersonaData data;
    public IEnumerable<PersonaModel> GetAll(PersonaModel c) => data.GetAll(c);
    public PersonaBusiness()
    {
        data = new PersonaData();
    }
    public void Dispose() => data.Dispose();

}