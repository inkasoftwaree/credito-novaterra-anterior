using Mozo.Model.Maestro;
using Mozo.Model.Seguridad;
using Mozo.SeguridadData.Login;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	14/11/2022	Created
///</history>
namespace Mozo.SeguridadBusiness.Login;
public class SignUpBusiness : IDisposable
{
    SignUpData data;

    public SignUpBusiness()
    {
        data = new SignUpData();
    }
    public void Dispose() => data.Dispose();

    public PermisoModel Insert(PersonaModel c) => data.Insert(c);
    public PermisoModel AddApp(PersonaModel c) => data.AddApp(c);
}