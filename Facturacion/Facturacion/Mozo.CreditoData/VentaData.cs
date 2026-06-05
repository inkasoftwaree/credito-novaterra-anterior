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
/// t[Jonatan Abregu]	16/11/2021	Created
///</history>
namespace Mozo.CreditoData
{
    public partial class VentaData : IDisposable
    {
        BaseData access;
        public int Insert(VentaModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoProyecto", c.CoProyecto),
                new Parameter("@CoEtapa", c.CoEtapa ),
                new Parameter("@CoCredito", c.CoCredito ),
                new Parameter("@CoVenta", c.CoVenta ),
                new Parameter("@CoTipoDocumentoTributario", c.CoTipoDocumentoTributario  ),
                new Parameter("@FeDocumento", c.FeDocumento.FechaBd() ),
                new Parameter("@CoCorrelativo", c.CoCorrelativo),
                new Parameter("@NuDocumento", c.NuDocumento),
                new Parameter("@TxDescripcion", c.TxDescripcion),
                new Parameter("@CoUsuCre", c.CoUsuarioLogin)
            };
            var result = access.ExecuteScalar<int>(
            "USP_VENTA_INSERT"
            , ref parm
            );
            return result;
        }

        public int Update(VentaModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoProyecto", c.CoProyecto),
                new Parameter("@CoEtapa", c.CoEtapa ),
                new Parameter("@CoCredito", c.CoCredito ),
                new Parameter("@CoVenta", c.CoVenta ),
                new Parameter("@CoCliente", c.CoCliente),
                new Parameter("@CoTipoDocumentoTributario", c.CoTipoDocumentoTributario  ),
                new Parameter("@FeDocumento", c.FeDocumento.FechaBd() ),
                 new Parameter("@CoCorrelativo", c.CoCorrelativo),
                new Parameter("@NuDocumento", c.NuDocumento),
                new Parameter("@TxDescripcion", c.TxDescripcion  ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin)
            };
            var result = access.ExecuteScalar<int>(
            "USP_VENTA_UPDATE"
            , ref parm
            );
            return result;
        }


        public int UpdateState(VentaModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoVenta", c.CoVenta ),
                new Parameter("@CoEstReg", c.CoEstReg ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };
            var result = access.ExecuteScalar<int>(
            "USP_VENTA_UPDATESTATE"
            , ref parm
            );
            return result;
        }

        public int UpdateNotaCredito(VentaModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoVenta", c.CoVenta ),
                new Parameter("@CoNotaCredito", c.CoNotaCredito ),
                new Parameter("@CoMotivo", c.CoMotivo ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };
            var result = access.ExecuteScalar<int>(
            "USP_VENTA_UPDATENOTACREDITO"
            , ref parm
            );
            return result;
        }

        public int UpdateVentaReemplazo(VentaModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoVenta", c.CoVenta ),
                new Parameter("@CoVentaReemplazo", c.CoVentaReemplazo ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };
            var result = access.ExecuteScalar<int>(
            "USP_VENTA_UPDATEVENTAREEMPLAZO"
            , ref parm
            );
            return result;
        }

        public int DeleteById(VentaModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoVenta", c.CoVenta),
                new Parameter("@CoUsuEli", c.CoUsuarioLogin)
            };
            var result = access.ExecuteScalar<int>(
            "USP_VENTA_DELETEBYID"
            , ref parm
            );
            return result;
        }

        public int UpdateMonto(VentaModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoVenta", c.CoVenta ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin)
            };
            var result = access.ExecuteScalar<int>(
            "USP_VENTA_UPDATEMONTO"
            , ref parm
            );
            return result;
        }


        public VentaModel GetById(VentaModel? c)
        {
            var parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoVenta", c.CoVenta )
            };
            try
            {
                var result = access.ExecuteReader<VentaModel>(
                "USP_VENTA_SELBYID"
                , ref parm
                ).FirstOrDefault();
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public CreditoModel GetByUnique(VentaModel c)
        {
            var parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoTipoDocumentoTributario", c.CoTipoDocumentoTributario ),
                new Parameter("@NuDocumento", c.NuDocumento )
            };
            try
            {
                var result = access.ExecuteReader<CreditoModel>(
                "USP_VENTA_BYUNIQUE"
                , ref parm
                ).FirstOrDefault();
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public IEnumerable<VentaModel> GetAllByCuota(VentaModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoCredito", c.CoCredito),
                new Parameter("@CoCuota", c.CoCuota),
                new Parameter("@CoTipoDocumentoTributario", c.CoTipoDocumentoTributario)
            };
            var result = access.ExecuteReader<VentaModel>(
            "USP_VENTA_SELALLBYCUOTA"
            , ref parm
            );
            return result;
        }

        public IEnumerable<VentaModel> GetAllByCredito(VentaModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoCredito", c.CoCredito),
                new Parameter("@CoTipoDocumentoTributario", c.CoTipoDocumentoTributario)
            };
            var result = access.ExecuteReader<VentaModel>(
            "USP_VENTA_SELALLBYCREDITO"
            , ref parm
            );
            return result;
        }



        public IEnumerable<VentaModel> GetAllSinUsoByCredito(VentaModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoCredito", c.CoCredito),
                  new Parameter("@CoTipoDocumentoTributario", c.CoTipoDocumentoTributario)
            };
            var result = access.ExecuteReader<VentaModel>(
            "USP_VENTA_SELALLUNUSEBYCREDITO"
            , ref parm
            );
            return result;
        }

        public IEnumerable<VentaModel> GetAllNotaCreditoByCredito(VentaModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoCredito", c.CoCredito)
            };
            var result = access.ExecuteReader<VentaModel>(
            "USP_VENTA_SELALLNOTACREDITOBYCREDITO"
            , ref parm
            );
            return result;
        }


        public VentaData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Urbano);
        }
        public void Dispose() => access.Dispose();



    }
}