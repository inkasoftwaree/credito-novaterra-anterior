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

public class ModuloBusiness : IDisposable
{
    ModuloData data;

    public ModuloBusiness()
    {
        data = new ModuloData();
    }
    public void Dispose() => data.Dispose();

    public int Insert(ModuloModel c) => data.Insert(c);
    public int Update(ModuloModel c) => data.Update(c);
    public int UpdateState(ModuloModel c) => data.UpdateState(c);
    public int Delete(ModuloModel c) => data.Delete(c);
    public IEnumerable<ModuloModel> GetAll() => data.GetAll();
    public IEnumerable<ModuloModel> GetAllActivo() => data.GetAllActivo();
    public IEnumerable<ModuloModel> GetAllActivoSinArea() => data.GetAllActivoSinArea();
    public ModuloModel GetById(ModuloModel c) => data.GetById(c);
}