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

public class EmpresaModuloBusiness : IDisposable
{
    EmpresaModuloData data;

    public EmpresaModuloBusiness()
    {
        data = new EmpresaModuloData();
    }
    public void Dispose() => data.Dispose();

    public int Update(EmpresaModuloModel c) => data.Update(c);
    public int UpdateOnlyTypeMasterTable(EmpresaModuloModel c) => data.UpdateOnlyTypeMasterTable(c);
    public IEnumerable<EmpresaModuloModel> GetAll(EmpresaModuloModel c)
    {

        IEnumerable<EmpresaModuloModel> lst = data.GetAll(c);
        lst = lst.OrderBy(x => x.NuOrden);
        return lst;

    }
    public IEnumerable<EmpresaModuloModel> GetAllActivo(EmpresaModuloModel c)
    {

        IEnumerable<EmpresaModuloModel> lst = data.GetAllActivo(c);
        lst = lst.OrderBy(x => x.NuOrden);
        return lst;

    }
}