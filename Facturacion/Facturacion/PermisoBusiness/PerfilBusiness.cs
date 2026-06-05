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

public class PerfilBusiness : IDisposable
{
    PerfilData data;

    public PerfilBusiness()
    {
        data = new PerfilData();
    }
    public void Dispose() => data.Dispose();

    public int Insert(PerfilModel c) => data.Insert(c);
    public int Update(PerfilModel c) => data.Update(c);
    public int UpdateState(PerfilModel c) => data.UpdateState(c);
    public int Delete(PerfilModel c) => data.Delete(c);
    public int SetDefault(PerfilModel c) => data.SetDefault(c);
    public IEnumerable<PerfilModel> GetAll(PerfilModel c) => data.GetAll(c);
    public IEnumerable<PerfilModel> GetAllActivo(PerfilModel c) => data.GetAllActivo(c);
    public PerfilModel GetById(PerfilModel c) => data.GetById(c);
    public PerfilModel GetDefault(PerfilModel c) => data.GetDefault(c);
}