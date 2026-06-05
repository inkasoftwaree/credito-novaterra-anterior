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

public class ModuloUsuarioBusiness : IDisposable
{
    ModuloUsuarioData data;

    public ModuloUsuarioBusiness()
    {
        data = new ModuloUsuarioData();
    }
    public void Dispose() => data.Dispose();

    public int Insert(ModuloUsuarioModel c) => data.Insert(c);
    public int Update(ModuloUsuarioModel c) => data.Update(c);
    public int UpdateConfiguracion(ModuloUsuarioModel c) => data.UpdateConfiguracion(c);
    public int Delete(ModuloUsuarioModel c) => data.Delete(c);
    public IEnumerable<ModuloUsuarioModel> GetAllModulo(ModuloUsuarioModel c) => data.GetAllModulo(c);
    public IEnumerable<ModuloUsuarioModel> GetAllPersona(ModuloUsuarioModel c) => data.GetAllPersona(c);
    public ModuloUsuarioModel GetById(ModuloUsuarioModel c) => data.GetById(c);
    public ModuloUsuarioModel SelByModuloAndPersona(ModuloUsuarioModel c) => data.SelByModuloAndPersona(c);
}