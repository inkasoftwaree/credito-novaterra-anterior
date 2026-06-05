using Mozo.InventarioData;
using Mozo.Model.Inventario;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	14/11/2022	Created
///</history>
namespace Mozo.InventarioBusiness
{
    public class MarcaBusiness : IDisposable
    {
        MarcaData data;
        public int Insert(MarcaModel c) => data.Insert(c);
        public int Update(MarcaModel c) => data.Update(c);
        public int Delete(MarcaModel c) => data.Delete(c);
        public IEnumerable<MarcaModel> GetAll(MarcaModel c) => data.GetAll(c);
        public MarcaModel? GetById(MarcaModel? c) => data.GetById(c);
        public MarcaModel? GetOrdenNext(MarcaModel? c) => data.GetOrdenNext(c);
        public int UpdateState(MarcaModel c) => data.UpdateState(c);
        public IEnumerable<MarcaModel> GetAllActive(MarcaModel c) => data.GetAllActive(c);
        public int UpdateArchivo(MarcaModel c) => data.UpdateArchivo(c);
        public MarcaBusiness()
        {
            data = new MarcaData();
        }
        public void Dispose() => data.Dispose();
    }
}