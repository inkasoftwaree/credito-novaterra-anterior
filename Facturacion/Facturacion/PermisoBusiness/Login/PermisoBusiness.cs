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
namespace Mozo.SeguridadBusiness.Login
{
    public class PermisoBusiness : IDisposable
    {
        PermisoData data;
        public PersonaModel GetByUser(PermisoModel c) => data.GetByUser(c);
        public PersonaModel GetById(PermisoModel c) => data.GetById(c);
        public PersonaModel GetByCuenta(PermisoModel c) => data.GetByCuenta(c);
        public int UpdateLanguage(PermisoModel c) => data.UpdateLanguage(c);
        public PermisoBusiness()
        {
            data = new PermisoData();
        }
        public void Dispose() => data.Dispose();
    }
}