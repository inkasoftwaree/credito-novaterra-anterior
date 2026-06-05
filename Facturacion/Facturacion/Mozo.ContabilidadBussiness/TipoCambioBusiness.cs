using Mozo.ContabilidadData;
using Mozo.Model.Contabilidad;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	14/11/2022	Created
///</history>
namespace Mozo.ContabilidadBusiness
{
    public class TipoCambioBusiness : IDisposable
    {
        TipoCambioData data;

        public int Insert(TipoCambioModel? c) => data.Insert(c);
        public int InsertByFecha(TipoCambioModel? c) => data.InsertByFecha(c);

        public int Update(TipoCambioModel? c) => data.Update(c);

        public int Delete(TipoCambioModel? c) => data.Delete(c);

        public IEnumerable<TipoCambioModel> GetAll(TipoCambioModel? c) => data.GetAll(c);

        public TipoCambioModel GetById(TipoCambioModel? c) => data.GetById(c);

        public TipoCambioModel GetLast(TipoCambioModel? c) => data.GetLast(c);

        public TipoCambioBusiness()
        {
            data = new TipoCambioData();
        }
        public void Dispose() => data.Dispose();

    }
}