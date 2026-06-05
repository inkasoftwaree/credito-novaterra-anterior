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
public class IngresoBusiness : IDisposable
{
    IngresoData data;

    public IngresoBusiness()
    {
        data = new IngresoData();
    }
    public void Dispose() => data.Dispose();

    public int Insert(IngresoModel c) => data.Insert(c);

    public IngresoModel GetByIdActive(IngresoModel c) => data.GetByIdActive(c);
    public int UpdateReNewToken(IngresoModel c) => data.UpdateReNewToken(c);
    public int UpdateRevokeToken(IngresoModel c) => data.UpdateRevokeToken(c);
    public int UpdateCloseToken(IngresoModel c) => data.UpdateCloseToken(c);
}