using Mozo.CreditoData;
using Mozo.Model.Urbano;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	16/11/2021	Created
///</history>
namespace Mozo.CreditoBusiness.Reporte
{
    public class ComisionBusiness : IDisposable
    {
        ComisionData data;

        public IEnumerable<ComisionModel> GetAll(ComisionModel c) => data.GetAll(c);

        public ComisionBusiness()
        {
            data = new ComisionData();
        }
        public void Dispose() => data.Dispose();


    }
}