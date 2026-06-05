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
    public class DocPagoBusiness : IDisposable
    {
        DocPagoData data;

        public DocPagoModel? GetById(DocPagoModel? c) => data.GetById(c);

        public CreditoModel? GetByUnique(DocPagoModel? c) => data.GetByUnique(c);
        //public DocPagoModel GetByOperacion(DocPagoModel c) => data.GetByOperacion(c);
        //public IEnumerable<DocPagoModel> GetAllByCuota(DocPagoModel c) => data.GetAllByCuota(c);
        public IEnumerable<DocPagoModel> GetAllByCreditoSinUso(DocPagoModel c) => data.GetAllByCreditoSinUso(c);
        public IEnumerable<DocPagoModel> GetAllByCredito(DocPagoModel c) => data.GetAllByCredito(c);
        public IEnumerable<DocPagoModel> GetAllByVenta(DocPagoModel c) => data.GetAllByVenta(c);
        public int Insert(DocPagoModel c) => data.Insert(c);
        public int Delete(DocPagoModel c) => data.Delete(c);

        public int Update(DocPagoModel c) => data.Update(c);
        //public int Update2(DocPagoModel c) => data.Update2(c);
        public int UpdateFile(DocPagoModel c) => data.UpdateFile(c);


        public DocPagoBusiness()
        {
            data = new DocPagoData();
        }
        public void Dispose() => data.Dispose();

    }
}