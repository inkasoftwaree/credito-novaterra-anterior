using Mozo.Comun.Data;
using Mozo.Comun.Helper.Enu;
using Mozo.Model.Urbano;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	21/12/2021	Created
///</history>
namespace Mozo.CreditoData
{
    public partial class EtapaCostoData : IDisposable
    {
        BaseData access;
        public int Insert(EtapaCostoModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoProyecto", c.CoProyecto ),
                new Parameter("@CoEtapa", c.CoEtapa ),
                new Parameter("@CoEtapaCosto", c.CoEtapaCosto ),
                new Parameter("@NoCaracteristica", c.NoCaracteristica ),
                new Parameter("@SsCosto", c.SsCosto ),
                new Parameter("@NoColor", c.NoColor ),
                new Parameter("@CoUsuCre", c.CoUsuarioLogin )
                };
            var result = access.ExecuteScalar<int>(
            "USP_ETAPACOSTO_INSERT"
            , ref parm
            );
            return result;
        }

        public int Update(EtapaCostoModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoProyecto", c.CoProyecto ),
                new Parameter("@CoEtapa", c.CoEtapa ),
                new Parameter("@CoEtapaCosto", c.CoEtapaCosto ),
                new Parameter("@NoCaracteristica", c.NoCaracteristica ),
                new Parameter("@SsCosto", c.SsCosto ),
                new Parameter("@NoColor", c.NoColor ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin )
                };
            var result = access.ExecuteScalar<int>(
            "urbano.USP_ETAPACOSTO_UPDATE"
            , ref parm
            );
            return result;
        }

        public int Delete(EtapaCostoModel c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoEtapaCosto", c.CoEtapaCosto ),
                new Parameter("@CoUsuEli", c.CoUsuarioLogin)
            };
            var result = access.ExecuteScalar<int>(
            "USP_ETAPACOSTO_DELETEBYID"
            , ref parm
            );
            return result;
        }

        public IEnumerable<EtapaCostoModel> GetAll(EtapaCostoModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoEtapa", c.CoEtapa ),
                };
            var result = access.ExecuteReader<EtapaCostoModel>(
            "USP_ETAPACOSTO_SELALL"
            , ref parm
            );
            return result;
        }

        public IEnumerable<EtapaCostoModel> GetActiveAll(EtapaCostoModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoEtapa", c.CoEtapa ),
                };
            var result = access.ExecuteReader<EtapaCostoModel>(
            "USP_ETAPACOSTO_SELACTIVEALL"
            , ref parm
            );
            return result;
        }

        public EtapaCostoModel GetById(EtapaCostoModel c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoEtapaCosto", c.CoEtapaCosto ),
                };
            try
            {
                var result = access.ExecuteReader<EtapaCostoModel>(
                "USP_ETAPACOSTO_SELBYID"
                , ref parm
                ).FirstOrDefault();
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public EtapaCostoData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Urbano);
        }
        public void Dispose() => access.Dispose();

    }
}