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
public class TipoBusiness : IDisposable
{
    TipoData data;
    public int Insert(TipoModel c) => data.Insert(c);
    public int Update(TipoModel c) => data.Update(c);
    public int UpdateState(TipoModel c) => data.UpdateState(c);
    public int Delete(TipoModel c) => data.Delete(c);
    public IEnumerable<TipoModel> GetAll(TipoModel c) => data.GetAll(c);
    public IEnumerable<TipoModel> GetAllHijo(TipoModel c) => data.GetAllHijo(c);
    public TipoModel? GetById(TipoModel? c) => data.GetById(c);
    public TipoModel? GetOrdenNext(TipoModel? c) => data.GetOrdenNext(c);
    public TipoModel? GetByIdGrupo(TipoModel? c) => data.GetByIdGrupo(c);
    public IEnumerable<TipoModel> GetAllActivo(TipoModel c) => data.GetAllActivo(c);
    public IEnumerable<TipoModel> GetAllHijoActivo(TipoModel c) => data.GetAllHijoActivo(c);
    public IEnumerable<TipoModel> GetAllHijoActivoXGrupo(TipoModel c) => data.GetAllHijoActivoXGrupo(c);
    public IEnumerable<TipoModel> GetAllGrupo(TipoModel c) => data.GetAllGrupo(c);
    public int UpdateDefault(TipoModel c) => data.UpdateDefault(c);
    public TipoModel GetDefault(TipoModel c) => data.GetDefault(c);

    public TipoBusiness()
    {
        data = new TipoData();
    }
    public void Dispose() => data.Dispose();

}