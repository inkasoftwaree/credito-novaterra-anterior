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
public class EmpresaBusiness : IDisposable
{
    EmpresaData data;

    public EmpresaBusiness()
    {
        data = new EmpresaData();
    }
    public void Dispose() => data.Dispose();

    public int Insert(EmpresaModel c) => data.Insert(c);
    public int Update(EmpresaModel c) => data.Update(c);
    public int UpdateState(EmpresaModel c) => data.UpdateState(c);
    public int Delete(EmpresaModel c) => data.Delete(c);
    public IEnumerable<EmpresaModel> GetAll(EmpresaModel c) => data.GetAll(c);
    public IEnumerable<EmpresaModel> GetAllActivo(EmpresaModel c) => data.GetAllActivo(c);
    public EmpresaModel GetById(EmpresaModel c) => data.GetById(c);
    public int UpdateFile(EmpresaModel c) => data.UpdateFile(c);
    public int UpdateFileLogoLight(EmpresaModel c) => data.UpdateFileLogoLight(c);

    //public ArchivoModel GetByIdArchivo(EmpresaModel c)
    //{
    //    ArchivoEntity result = _unitOfWork.GetByIdArchivo(EmpresaMapper.Map(c));
    //    return result.Mapper<ArchivoModel>();
    //}
}