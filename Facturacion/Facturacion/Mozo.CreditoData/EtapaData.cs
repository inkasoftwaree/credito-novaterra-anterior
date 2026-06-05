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
namespace Mozo.CreditoData
{
    public partial class EtapaData : IDisposable
    {
        BaseData access;
        public int Insert(EtapaModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoProyecto", c.CoProyecto ),
                new Parameter("@CoEtapa", c.CoEtapa ),
                new Parameter("@NoEtapa", c.NoEtapa ),

                new Parameter("@NuArea", c.NuArea ),
                new Parameter("@PqTEA", c.PqTEA ),
                new Parameter("@PqITF", c.PqITF ),
                new Parameter("@SsBono", c.SsBono ),
                new Parameter("@NoLimiteNorte", c.NoLimiteNorte ),
                new Parameter("@NoLimiteEste", c.NoLimiteEste ),
                new Parameter("@NoLimiteSur", c.NoLimiteSur ),
                new Parameter("@NoLimiteOeste", c.NoLimiteOeste ),

                new Parameter("@CoUsuCre", c.CoUsuarioLogin )
                };
            var result = access.ExecuteScalar<int>(
            "USP_ETAPA_INSERT"
            , ref parm
            );
            return result;
        }

        public int Update(EtapaModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoProyecto", c.CoProyecto ),
                new Parameter("@CoEtapa", c.CoEtapa ),
                new Parameter("@NoEtapa", c.NoEtapa ),
                new Parameter("@NuArea", c.NuArea ),
                new Parameter("@PqTEA", c.PqTEA ),
                new Parameter("@PqITF", c.PqITF ),
                new Parameter("@SsBono", c.SsBono ),
                new Parameter("@NoLimiteNorte", c.NoLimiteNorte ),
                new Parameter("@NoLimiteEste", c.NoLimiteEste ),
                new Parameter("@NoLimiteSur", c.NoLimiteSur ),
                new Parameter("@NoLimiteOeste", c.NoLimiteOeste ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };
            var result = access.ExecuteScalar<int>(
            "USP_ETAPA_UPDATE"
            , ref parm
            );
            return result;
        }


        public int UpdateState(EtapaModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoEtapa", c.CoEtapa ),
                new Parameter("@CoEstReg", c.CoEstReg ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };
            var result = access.ExecuteScalar<int>(
            "USP_ETAPA_UPDATESTATE"
            , ref parm
            );
            return result;
        }
        public int Delete(EtapaModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoEtapa", c.CoEtapa ),
                new Parameter("@CoUsuEli", c.CoUsuarioLogin)
            };
            var result = access.ExecuteScalar<int>(
            "USP_ETAPA_DELETEBYID"
            , ref parm
            );
            return result;
        }

        public IEnumerable<EtapaModel> GetAll(EtapaModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoProyecto", c.CoProyecto )
            };
            var result = access.ExecuteReader<EtapaModel>(
            "USP_ETAPA_SELALL"
            , ref parm
            );
            return result;
        }


        public IEnumerable<EtapaModel> GetAllActive(EtapaModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                 new Parameter("@CoProyecto", c.CoProyecto )
            };
            var result = access.ExecuteReader<EtapaModel>(
            "USP_ETAPA_SELALLACTIVE"
            , ref parm
            );
            return result;
        }

        public EtapaModel GetById(EtapaModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoEtapa", c.CoEtapa )
            };
            try
            {
                var result = access.ExecuteReader<EtapaModel>(
                "USP_ETAPA_SELBYID"
                , ref parm
                ).FirstOrDefault();
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public EtapaData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Urbano);
        }
        public void Dispose() => access.Dispose();
    }
}