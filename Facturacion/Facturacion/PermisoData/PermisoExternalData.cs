using Mozo.Comun.Data;
using Mozo.Comun.Helper.Enu;
using Mozo.Model.Seguridad;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	14/11/2022	Created
///</history>
namespace Mozo.MaestroData;

public partial class PermisoExternalData : IDisposable
{
    BaseData access;
    public PermisoExternalData()
    {
        access = new BaseData(EnuCommon.Bd.Schema.Seguridad);
    }
    public void Dispose() => access.Dispose();

    public int Insert(PermisoModel Permiso, ModuloUsuarioModel ModuloUsuario)
    {
        var CoPermiso = Insert(Permiso);
        if (CoPermiso > 0)
        {
            Insert(ModuloUsuario);
            return CoPermiso;
        }

        return CoPermiso;
    }
}