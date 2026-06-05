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
public class ModuloUsuarioBusiness : IDisposable
{
    ModuloUsuarioData data;

    public ModuloUsuarioBusiness()
    {
        data = new ModuloUsuarioData();
    }
    public void Dispose() => data.Dispose();

    public IEnumerable<ModuloUsuarioModel> GetAllPersona(ModuloUsuarioModel c) => data.GetAllPersona(c);

    //public IEnumerable<ModuloUsuarioModel> _GetAllPersona(ModuloUsuarioModel c)
    //{
    //    var result = _unitOfWork._GetAllPersona(ModuloUsuarioMapper.Map(c));
    //    return result.Select(ModuloUsuarioMapper.Map);
    //}

    public ModuloUsuarioModel GetById(ModuloUsuarioModel c) => data.GetById(c);
    public ModuloUsuarioModel GetByModulo(ModuloUsuarioModel c) => data.GetByModulo(c);
}