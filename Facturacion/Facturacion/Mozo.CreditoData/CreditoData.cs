using Mozo.Comun.Data;
using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.Model.Urbano;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	14/11/2022	Created
///</history>

namespace Mozo.CreditoData;
public class CreditoData : IDisposable
{
    BaseData access;
    public int Insert(CreditoModel c)
    {
        Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoProyecto", c.CoProyecto ),
                new Parameter("@CoCredito", c.CoCredito ),
                new Parameter("@CoCliente", c.CoCliente ),
                new Parameter("@CoEtapa", c.CoEtapa ),
                new Parameter("@CoLote", c.CoLote ),
                new Parameter("@SsCostoTotal", c.SsCostoTotal ),
                new Parameter("@SsDescuento", c.SsDescuento ),
                new Parameter("@CoBono", c.CoBono),
                new Parameter("@FeCredito", c.FeCredito.FechaBd()),
                new Parameter("@CoVendedor", c.CoVendedor),
                new Parameter("@CoModoPago", c.CoModoPago),
                new Parameter("@CoCreditoRef", c.CoCreditoRef),
                  new Parameter("@CoEstadoBono", c.CoEstadoBono),
                  new Parameter("@CoContrato", c.CoContrato),



                    new Parameter("@FlContratoSeparacion", c.FlContratoSeparacion),
                     new Parameter("@FlContratoNovaterra", c.FlContratoNovaterra),
                      new Parameter("@FlFormularioSTP", c.FlFormularioSTP),
                       new Parameter("@FlCronograma", c.FlCronograma),
                        new Parameter("@FlVoucherPago", c.FlVoucherPago),
                         new Parameter("@FlDniPropietario", c.FlDniPropietario),
                          new Parameter("@FlDniCargaFamiliar", c.FlDniCargaFamiliar),
                          new Parameter("@FlEntregado", c.FlEntregado),






                new Parameter("@CoUsuCre", c.CoUsuarioLogin )
            };
        var result = access.ExecuteScalar<int>(
        "USP_CREDITO_INSERT"
        , ref parm
        );
        return result;
    }

    public int Update(CreditoModel c)
    {
        Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoProyecto", c.CoProyecto ),
                new Parameter("@CoCredito", c.CoCredito ),
                new Parameter("@CoCliente", c.CoCliente ),
                new Parameter("@CoEtapa", c.CoEtapa ),
                new Parameter("@CoLote", c.CoLote ),
                new Parameter("@SsCostoTotal", c.SsCostoTotal ),
                new Parameter("@SsDescuento", c.SsDescuento ),
                new Parameter("@CoBono", c.CoBono),
                new Parameter("@FeCredito", c.FeCredito.FechaBd()),
                new Parameter("@CoVendedor", c.CoVendedor),
                new Parameter("@CoModoPago", c.CoModoPago),
                new Parameter("@CoCreditoRef", c.CoCreditoRef),
                   new Parameter("@CoEstadoBono", c.CoEstadoBono),
                    new Parameter("@CoContrato", c.CoContrato),




                    new Parameter("@FlContratoSeparacion", c.FlContratoSeparacion),
                     new Parameter("@FlContratoNovaterra", c.FlContratoNovaterra),
                      new Parameter("@FlFormularioSTP", c.FlFormularioSTP),
                       new Parameter("@FlCronograma", c.FlCronograma),
                        new Parameter("@FlVoucherPago", c.FlVoucherPago),
                         new Parameter("@FlDniPropietario", c.FlDniPropietario),
                          new Parameter("@FlDniCargaFamiliar", c.FlDniCargaFamiliar),
                          new Parameter("@FlEntregado", c.FlEntregado),


                new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };
        var result = access.ExecuteScalar<int>(
        "USP_CREDITO_UPDATE"
        , ref parm
        );
        return result;
    }

    public int UpdateCliente(CreditoModel c)
    {
        Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoCredito", c.CoCredito),
                new Parameter("@FeCredito", c.FeCredito.FechaBd()),
                new Parameter("@CoCliente", c.CoCliente),
                new Parameter("@CoVendedor", c.CoVendedor),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin)
            };
        var result = access.ExecuteScalar<int>(
        "USP_CREDITO_UPDATECLIENTE"
        , ref parm
        );
        return result;
    }


    public int UpdateState(CreditoModel c)
    {
        Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoCredito", c.CoCredito ),
                new Parameter("@CoEstReg", c.CoEstReg ),
                new Parameter("@CoMotivoAnulacion", c.CoMotivoAnulacion ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };
        var result = access.ExecuteScalar<int>(
        "USP_CREDITO_UPDATESTATE"
        , ref parm
        );
        return result;
    }

    public int Delete(CreditoModel c)
    {
        Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoCredito", c.CoCredito ),
                new Parameter("@CoUsuEli", c.CoUsuarioLogin)
            };
        var result = access.ExecuteScalar<int>(
        "USP_CREDITO_DELETEBYID"
        , ref parm
        );
        return result;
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
        "USP_CREDITO_SELALL"
        , ref parm
        );
        return result;
    }
    public IEnumerable<CreditoModel> GetPagoAll(CreditoModel c)
    {
        Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoProyecto", c.CoProyecto),
                new Parameter("@CoEtapa", c.CoEtapa),
                new Parameter("@NoInputSearch", c.NoInputSearch),
                new Parameter("@CoManzana", c.Lote.CoManzana),
                new Parameter("@CoModoPago", c.CoModoPago),
                new Parameter("@PageSize", c.PageSize),
                new Parameter("@PageIndex", c.PageIndex)
            };
        var result = access.ExecuteReader<CreditoModel>(
        "USP_CREDITO_SELPAGOALL"
        , ref parm
        );
        return result;
    }
    public CreditoModel? GetById(CreditoModel? c)
    {
        Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoCredito", c.CoCredito )
            };
        try
        {
            var result = access.ExecuteReader<CreditoModel?>(
            "USP_CREDITO_SELBYID"
            , ref parm
            ).FirstOrDefault();
            return result;
        }
        catch (Exception? ex)
        {
            throw ex;
        }
    }


    public CreditoModel QtPeriodo(CreditoModel c)
    {
        Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoCredito", c.CoCredito )
            };
        try
        {
            var result = access.ExecuteReader<CreditoModel>(
            "USP_CREDITO_QTPERIODO"
            , ref parm
            ).FirstOrDefault();
            return result;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public CreditoData()
    {
        access = new BaseData(EnuCommon.Bd.Schema.Urbano);
    }
    public void Dispose() => access.Dispose();

}