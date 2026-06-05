using Mozo.CreditoData;
using Mozo.Model.Urbano;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	02/03/2022	Created
///</history>
namespace Mozo.CreditoBusiness
{
    public class CambioTituloBusiness : IDisposable
    {
        CambioTituloData data;

        public IEnumerable<CambioTituloModel> GetAll(CambioTituloModel c) => data.GetAll(c);
        public CambioTituloModel GetById(CambioTituloModel c) => data.GetById(c);
        public int Insert(CambioTituloModel c) => data.Insert(c);
        public int Delete(CambioTituloModel c) => data.Delete(c);
        public CambioTituloBusiness()
        {
            data = new CambioTituloData();
        }
        public void Dispose() => data.Dispose();


    }
}