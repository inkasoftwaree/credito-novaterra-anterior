using Mozo.MaestroData;
using Mozo.Model.Maestro;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	18-04-2020	Created
///</history>
namespace Mozo.MaestroBusiness
{
    public class TipoPersonaBusiness : IDisposable
    {
        TipoPersonaData data;
        public TipoPersonaBusiness()
        {
            data = new TipoPersonaData();
        }
        public void Dispose() => data.Dispose();

        public IEnumerable<TipoPersonaModel> GetAllActiveByEmpresaAndPersona(TipoPersonaModel c) => data.GetAllActiveByEmpresaAndPersona(c);

        public IEnumerable<TipoPersonaModel> GetAllActiveByModulo(TipoPersonaModel c) => data.GetAllActiveByModulo(c);
        public IEnumerable<TipoPersonaModel> GetAllActiveByEmpresa(TipoPersonaModel c) => data.GetAllActiveByEmpresa(c);


        public int InsertAndUpdate(TipoPersonaModel c) => data.InsertAndUpdate(c);

    }
}