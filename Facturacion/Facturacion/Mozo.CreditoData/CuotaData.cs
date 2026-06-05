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
    public partial class CuotaData : IDisposable
    {
        BaseData access;

        public int InsertTipo1(CuotaModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoProyecto", c.CoProyecto),
                new Parameter("@CoEtapa", c.CoEtapa ),
                new Parameter("@CoCredito", c.CoCredito ),
                new Parameter("@CoCuotaProceso", c.CoCuotaProceso ),
                new Parameter("@CoCuota", c.CoCuota    ),
                new Parameter("@SsAmortizacion", c.SsAmortizacion ),
                new Parameter("@SsInteres", c.SsInteres  ),
                new Parameter("@SsMora", c.SsMora ),
                new Parameter("@FeVencimiento", c.FeVencimiento.FechaBd()),
                new Parameter("@TxDescripcion", c.TxDescripcion  ),
                new Parameter("@CoUsuCre", c.CoUsuarioLogin )
            };
            var result = access.ExecuteScalar<int>(
            "USP_CUOTA_INSERTTIPO1"
            , ref parm
            );
            return result;
        }
        public int InsertTipo2(CuotaModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoProyecto", c.CoProyecto),
                new Parameter("@CoEtapa", c.CoEtapa ),
                new Parameter("@CoCredito", c.CoCredito ),
                new Parameter("@CoCuotaProceso", c.CoCuotaProceso ),
                new Parameter("@CoCuota", c.CoCuota    ),
                new Parameter("@SsAmortizacion", c.SsAmortizacion ),
                new Parameter("@SsInteres", c.SsInteres  ),
                new Parameter("@SsMora", c.SsMora ),
                new Parameter("@FeVencimiento", c.FeVencimiento.FechaBd() ),

                new Parameter("@TxDescripcion", c.TxDescripcion  ),
                new Parameter("@CoUsuCre", c.CoUsuarioLogin )
            };
            var result = access.ExecuteScalar<int>(
            "USP_CUOTA_INSERTTIPO2"
            , ref parm
            );
            return result;
        }

        public int InsertTipo3(CuotaModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoProyecto", c.CoProyecto),
                new Parameter("@CoEtapa", c.CoEtapa ),
                new Parameter("@CoCredito", c.CoCredito ),
                new Parameter("@CoCuotaProceso", c.CoCuotaProceso ),
                new Parameter("@CoCuota", c.CoCuota    ),
                new Parameter("@NuPeriodo", c.NuPeriodo),
                new Parameter("@SsAmortizacion", c.SsAmortizacion ),
                new Parameter("@SsInteres", c.SsInteres  ),
                new Parameter("@SsMora", c.SsMora ),
                new Parameter("@FeVencimiento", c.FeVencimiento.FechaBd()),

                new Parameter("@TxDescripcion", c.TxDescripcion  ),
                new Parameter("@CoUsuCre", c.CoUsuarioLogin )
            };
            var result = access.ExecuteScalar<int>(
            "USP_CUOTA_INSERTTIPO3"
            , ref parm
            );
            return result;
        }

        public int InsertTipo4(CuotaModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoProyecto", c.CoProyecto),
                new Parameter("@CoEtapa", c.CoEtapa ),
                new Parameter("@CoCredito", c.CoCredito ),
                new Parameter("@CoCuotaProceso", c.CoCuotaProceso ),
                new Parameter("@CoCuota", c.CoCuota    ),
                new Parameter("@SsAmortizacion", c.SsAmortizacion ),
                new Parameter("@FeVencimiento", c.FeVencimiento.FechaBd() ),

                new Parameter("@TxDescripcion", c.TxDescripcion  ),
                new Parameter("@CoUsuCre", c.CoUsuarioLogin )
            };
            var result = access.ExecuteScalar<int>(
            "USP_CUOTA_INSERTTIPO4"
            , ref parm
            );
            return result;
        }

        public int UpdateTipo1(CuotaModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoProyecto", c.CoProyecto),
                new Parameter("@CoEtapa", c.CoEtapa),
                new Parameter("@CoCredito", c.CoCredito),
                new Parameter("@CoCuotaProceso", c.CoCuotaProceso),
                new Parameter("@CoCuota", c.CoCuota),
                new Parameter("@SsAmortizacion", c.SsAmortizacion),
                new Parameter("@SsInteres", c.SsInteres),
                new Parameter("@SsMora", c.SsMora),
                new Parameter("@FeVencimiento", c.FeVencimiento.FechaBd()),


                new Parameter("@TxDescripcion", c.TxDescripcion),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin)
            };
            var result = access.ExecuteScalar<int>(
            "USP_CUOTA_UPDATETIPO1"
            , ref parm
            );
            return result;
        }
        public int UpdateTipo2(CuotaModel c)
        {
            Parameter[] parm = new Parameter[] {
                   new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoProyecto", c.CoProyecto),
                new Parameter("@CoEtapa", c.CoEtapa),
                new Parameter("@CoCredito", c.CoCredito),
                new Parameter("@CoCuotaProceso", c.CoCuotaProceso),
                new Parameter("@CoCuota", c.CoCuota),
                new Parameter("@SsAmortizacion", c.SsAmortizacion),
                new Parameter("@SsInteres", c.SsInteres),
                new Parameter("@SsMora", c.SsMora),
                new Parameter("@FeVencimiento", c.FeVencimiento.FechaBd()),


                new Parameter("@TxDescripcion", c.TxDescripcion),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin)
            };
            var result = access.ExecuteScalar<int>(
            "USP_CUOTA_UPDATETIPO2"
            , ref parm
            );
            return result;
        }
        public int UpdateTipo3(CuotaModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoProyecto", c.CoProyecto),
                new Parameter("@CoEtapa", c.CoEtapa),
                new Parameter("@CoCredito", c.CoCredito),
                new Parameter("@CoCuotaProceso", c.CoCuotaProceso),
                new Parameter("@CoCuota", c.CoCuota),
                new Parameter("@NuPeriodo", c.NuPeriodo),
                new Parameter("@CoCuotaAnterior", c.CoCuotaAnterior),
                new Parameter("@NuPeriodo", c.NuPeriodo),
                new Parameter("@SsAmortizacion", c.SsAmortizacion),
                new Parameter("@SsInteres", c.SsInteres),
                new Parameter("@SsMora", c.SsMora),
                new Parameter("@FeVencimiento", c.FeVencimiento.FechaBd()),

                new Parameter("@TxDescripcion", c.TxDescripcion),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin)
            };
            var result = access.ExecuteScalar<int>(
            "USP_CUOTA_UPDATETIPO3"
            , ref parm
            );
            return result;
        }
        public int UpdateTipo4(CuotaModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoProyecto", c.CoProyecto),
                new Parameter("@CoEtapa", c.CoEtapa),
                new Parameter("@CoCredito", c.CoCredito),
                new Parameter("@CoCuotaProceso", c.CoCuotaProceso),
                new Parameter("@CoCuota", c.CoCuota),
                new Parameter("@SsAmortizacion", c.SsAmortizacion),
                new Parameter("@FeVencimiento", c.FeVencimiento.FechaBd()),

                new Parameter("@TxDescripcion", c.TxDescripcion),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin)
            };
            var result = access.ExecuteScalar<int>(
            "USP_CUOTA_UPDATETIPO4"
            , ref parm
            );
            return result;
        }
        public int Cronograma(CuotaModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoCredito", c.CoCredito ),
                new Parameter("@CoUsuCre", c.CoUsuarioLogin )
            };
            var result = access.ExecuteScalar<int>(
            "USP_CUOTA_CRONOGRAMA"
            , ref parm
            );
            return result;
        }


        public int UpdateTipo5(CuotaModel c)
        {

            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoCuota", c.CoCuota),
                new Parameter("@SsMora", c.SsMora),

                new Parameter("@TxDescripcion", c.TxDescripcion),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin)
            };
            var result = access.ExecuteScalar<int>(
            "USP_CUOTA_UPDATETIPO5"
            , ref parm
            );
            return result;
        }

        public int CronogramaUpdate(CuotaModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoCredito", c.CoCredito ),
                new Parameter("@CoCuota", c.CoCuota ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };
            var result = access.ExecuteScalar<int>(
            "USP_CUOTA_CRONOGRAMAUPDATE"
            , ref parm
            );
            return result;
        }
        public int UpdateTipo4Cronograma(CuotaModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoCredito", c.CoCredito ),
                new Parameter("@CoCuota", c.CoCuota ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };
            var result = access.ExecuteScalar<int>(
            "USP_CUOTA_UPDATETIPO4CRONOGRAMA"
            , ref parm
            );
            return result;
        }
        public int Verify(CuotaModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoCuota", c.CoCuota ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin)
                };
            var result = access.ExecuteScalar<int>(
            "USP_CUOTA_VERIFY"
            , ref parm
            );
            return result;
        }
        public int Delete(CuotaModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoCuota", c.CoCuota ),
                new Parameter("@CoUsuEli", c.CoUsuarioLogin)
                };
            var result = access.ExecuteScalar<int>(
            "USP_CUOTA_DELETEBYID"
            , ref parm
            );
            return result;
        }


        public int DeleteTipo5ByCredito(CuotaModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoCredito", c.CoCredito ),
                new Parameter("@CoCuotaProceso", c.CoCuotaProceso),
                new Parameter("@CoUsuEli", c.CoUsuarioLogin)
                };
            var result = access.ExecuteScalar<int>(
            "USP_CUOTA_DELETETIPO5BYCREDITO"
            , ref parm
            );
            return result;
        }
        //
        public IEnumerable<CuotaModel> GetAll(CuotaModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoCredito", c.CoCredito),
                  new Parameter("@CoEstReg", c.CoEstReg)
            };
            var result = access.ExecuteReader<CuotaModel>(
            "USP_CUOTA_SELALL"
            , ref parm
            );
            return result;
        }


        public CuotaModel GetById(CuotaModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoCuota", c.CoCuota)
            };
            try
            {
                var result = access.ExecuteReader<CuotaModel>(
                    "USP_CUOTA_SELBYID"
                , ref parm
                ).FirstOrDefault();
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public CuotaData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Urbano);
        }
        public void Dispose() => access.Dispose();



    }
}