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
namespace Mozo.SeguridadBusiness.Login;

public class EmpresaBusiness : IDisposable
{
    EmpresaData data;

    public EmpresaBusiness()
    {
        data = new EmpresaData();
    }
    public void Dispose() => data.Dispose();


    public EmpresaModel GetById(EmpresaModel c) => data.GetById(c);
    public IEnumerable<EmpresaModel> GetAll(EmpresaModel c) => data.GetAll(c);

}