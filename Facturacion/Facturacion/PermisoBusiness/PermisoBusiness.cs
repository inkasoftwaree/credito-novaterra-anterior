using Mozo.Model.Maestro;
using Mozo.Model.Seguridad;
using Mozo.SeguridadData;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	14/11/2022	Created
///</history>
namespace Mozo.SeguridadBusiness;
public class PermisoBusiness : IDisposable
{
    PermisoData data;

    public PermisoBusiness()
    {
        data = new PermisoData();
    }
    public void Dispose() => data.Dispose();

    public int Insert(PermisoModel c) => data.Insert(c);
    public int Update(PermisoModel c) => data.Update(c);
    public int UpdatePassword(PermisoModel c) => data.UpdatePassword(c);
    public int UpdateState(PermisoModel c) => data.UpdateState(c);
    public IEnumerable<PersonaModel> GetAllActivo(PermisoModel c) => data.GetAllActivo(c);
    public PersonaModel GetById(PermisoModel c) => data.GetById(c);
    public IEnumerable<PersonaModel> GetAll(PermisoModel c) => data.GetAll(c);
}