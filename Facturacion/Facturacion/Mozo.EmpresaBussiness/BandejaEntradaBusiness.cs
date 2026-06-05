using Mozo.EmpresaData;
using Mozo.Model.Empresa;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	14/11/2022	Created
///</history>
namespace Mozo.EmpresaBusiness
{
    public class BandejaEntradaBusiness : IDisposable
    {
        BandejaEntradaData data;
        public int UpdateState(BandejaEntradaModel c) => data.UpdateState(c);
        public int UpdateFavorito(BandejaEntradaModel c) => data.UpdateFavorito(c);
        public int Delete(BandejaEntradaModel c) => data.Delete(c);

        public IEnumerable<BandejaEntradaModel> GetAll(BandejaEntradaModel c) => data.GetAll(c);

        public BandejaEntradaModel GetById(BandejaEntradaModel c) => data.GetById(c);
        public int GetQtUnRead(BandejaEntradaModel c) => data.GetQtUnRead(c);

        public BandejaEntradaBusiness()
        {
            data = new BandejaEntradaData();
        }
        public void Dispose() => data.Dispose();

    }
}