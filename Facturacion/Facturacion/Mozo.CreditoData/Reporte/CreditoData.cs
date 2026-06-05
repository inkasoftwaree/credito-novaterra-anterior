using Mozo.Comun.Data;
using Mozo.Comun.Helper.Enu;
using Mozo.Model.Urbano;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	14/11/2022	Created
///</history>

namespace Mozo.CreditoData.Reporte;
public class CreditoData : IDisposable
{
    BaseData access;
    public CreditoModel? GetById(CreditoModel? c)
    {
        Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoCredito", c.CoCredito )
            };
        try
        {
            var result = access.ExecuteReader<CreditoModel>(
            "USP_CREDITO_RPTBYID"
            , ref parm
            ).FirstOrDefault();
            return result;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public IEnumerable<CreditoModel> GetAll(CreditoModel c)
    {
        Parameter[] parm = new Parameter[] {
              new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoProyecto", c.CoProyecto),
                new Parameter("@CoEtapa", c.CoEtapa),
                new Parameter("@NoInputSearch", c.NoInputSearch),
                new Parameter("@CoManzana", c.Lote.CoManzana),
                 new Parameter("@CoLote", c.Lote.CoLote),
                new Parameter("@CoModoPago", c.CoModoPago),
                new Parameter("@CoEstReg", c.CoEstReg),
                new Parameter("@CoMotivoAnulacion", c.CoMotivoAnulacion),
                new Parameter("@CoCredito", c.CoCredito)
            };
        var result = access.ExecuteReader<CreditoModel>(
        "USP_CREDITO_RPTALL"
        , ref parm
        );
        return result;
    }
    public CreditoData()
    {
        access = new BaseData(EnuCommon.Bd.Schema.Urbano);
    }
    public void Dispose() => access.Dispose();

}