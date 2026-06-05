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

public class ModuloBusiness : IDisposable
{
    ModuloData data;

    public ModuloBusiness()
    {
        data = new ModuloData();
    }
    public void Dispose() => data.Dispose();

    public IEnumerable<ModuloModel> GetAll() => data.GetAll();

    public ModuloModel GetById(ModuloModel c) => data.GetById(c);
}