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
public class RedirectBusiness : IDisposable
{
    RedirectData data;

    public RedirectBusiness()
    {
        data = new RedirectData();
    }
    public void Dispose() => data.Dispose();

    public int Insert(RedirectModel c) => data.Insert(c);

    public int Delete(RedirectModel c) => data.Delete(c);

    public RedirectModel GetById(RedirectModel c) => data.GetById(c);
}