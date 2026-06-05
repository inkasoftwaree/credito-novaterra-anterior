using Mozo.Comun.Data;
using Mozo.Comun.Helper.Enu;
using Mozo.Model.Urbano;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	16/11/2021	Created
///</history>
namespace Mozo.CreditoData.Reporte.CreditoAbogado
{
    public partial class DocPagoData : IDisposable
    {
        BaseData access;

        public IEnumerable<CreditoModel> GetAll(CreditoModel c)
        {
            Parameter[] parm = new Parameter[] {
              new Parameter("@CoEmpresa", c.CoEmpresa ),
              new Parameter("@CoProyecto", c.CoProyecto),
              new Parameter("@CoEtapa", c.CoEtapa),
              new Parameter("@NoInputSearch", c.NoInputSearch),
              new Parameter("@CoManzana", c.Lote?.CoManzana),
              new Parameter("@CoLote", c.Lote?.CoLote),
              new Parameter("@CoModoPago", c.CoModoPago),
              new Parameter("@CoCredito", c.CoCredito)
            };
            var result = access.ExecuteReader<CreditoModel>(
            "USP_DOCPAGO_RPTALL"
            , ref parm
            );
            return result;
        }
        public DocPagoData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Urbano);
        }
        public void Dispose() => access.Dispose();



    }
}