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
public class TipoGeneralBusiness : IDisposable
{
    TipoGeneralData data;

    public IEnumerable<TipoGeneralModel> GetAllActivo(TipoGeneralModel c) => data.GetAllActivo(c);
    public IEnumerable<TipoGeneralModel> GetAllActivoByModulo(TipoGeneralModel c) => data.GetAllActivoByModulo(c);
    public TipoGeneralModel GetById(TipoGeneralModel c) => data.GetById(c);

    public TipoGeneralModel GetByIdModulo(TipoGeneralModel c) => data.GetByIdModulo(c);


    public TipoGeneralBusiness()
    {
        data = new TipoGeneralData();
    }
    public void Dispose() => data.Dispose();

}