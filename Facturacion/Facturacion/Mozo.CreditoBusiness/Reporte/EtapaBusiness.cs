using Mozo.CreditoData.Reporte;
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
    public class EtapaBusiness : IDisposable
    {
        EtapaData data;
        public EtapaModel? GetById(EtapaModel? c) => data.GetById(c);
        public EtapaBusiness()
        {
            data = new EtapaData();
        }
        public void Dispose() => data.Dispose();


    }
}