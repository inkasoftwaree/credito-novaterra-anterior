using Mozo.SeguridadData;
using Mozo.Model.Seguridad;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	14/11/2022	Created
///</history>
namespace Mozo.SeguridadBusiness;

public class PermisoExternalBusiness : IDisposable
{
    PermisoExternalData data;

    public PermisoExternalBusiness()
    {
        data = new PermisoData();
    }
    public void Dispose() => data.Dispose();

    public int Insert(PermisoModel Permiso, ModuloUsuarioModel ModuloUsuario)
    {
        var result = 0;
        try
        {
            _unitOfWork.BeginTransaction();
            result = _unitOfWork.Insert(PermisoMapper.Map(Permiso), ModuloUsuarioMapper.Map(ModuloUsuario));
            if (result > 0)
                _unitOfWork.Commit();
            else
                _unitOfWork.Rollback();
        }
        catch (Exception ex)
        {
            _unitOfWork.Rollback();
            throw ex;
        }

        return result;
    }
}