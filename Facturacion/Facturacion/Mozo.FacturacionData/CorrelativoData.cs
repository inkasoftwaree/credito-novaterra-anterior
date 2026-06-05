using Mozo.Comun.Data;
using Mozo.Comun.Helper.Enu;
using Mozo.Model.Facturacion;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	14/11/2022	Created
///</history>
namespace Mozo.FacturacionData
{
    public class CorrelativoData : IDisposable
    {
        BaseData access;
        public int Insert(CorrelativoModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoCorrelativo", c.CoCorrelativo ),
                new Parameter("@CoLocal", c.CoLocal ),
                new Parameter("@CoTipoDocumento", c.CoTipoDocumento ),
                new Parameter("@NuSerie", c.NuSerie ),
                new Parameter("@NuDocumento", c.NuDocumento ),
                new Parameter("@CoUsuCre", c.CoUsuarioLogin )
            };

            var result = access.ExecuteScalar<int>(
            "USP_CORRELATIVO_INSERT"
            , ref parm
            );
            return result;
        }

        public int Update(CorrelativoModel c)
        {
            Parameter[] parm = new[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoCorrelativo", c.CoCorrelativo ),
                new Parameter("@CoLocal", c.CoLocal ),
                new Parameter("@CoTipoDocumento", c.CoTipoDocumento ),
                new Parameter("@NuSerie", c.NuSerie ),
                new Parameter("@NuDocumento", c.NuDocumento ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };
            var result = access.ExecuteScalar<int>(
                "USP_CORRELATIVO_UPDATE"
                , ref parm
                );
            return result;
        }

        public int UpdateState(CorrelativoModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoCorrelativo", c.CoCorrelativo ),
                new Parameter("@CoEstReg", c.CoEstReg ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin)
            };
            var result = access.ExecuteScalar<int>(
                "USP_CORRELATIVO_UPDATESTATE"
                , ref parm
                );
            return result;
        }

        public int SetDefault(CorrelativoModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoCorrelativo", c.CoCorrelativo ),
                new Parameter("@CoTipoDocumento", c.CoTipoDocumento ),
                new Parameter("@CoLocal", c.CoLocal ),
                new Parameter("@FlDefecto", c.FlDefecto ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin)
            };
            var result = access.ExecuteScalar<int>(
                "USP_CORRELATIVO_SETDEFAULT"
                , ref parm
                );
            return result;
        }

        public int Delete(CorrelativoModel c)
        {
            var parm = new Parameter[] {
                  new Parameter("@CoEmpresa", c.CoEmpresa ),
                  new Parameter("@CoCorrelativo", c.CoCorrelativo ),
                  new Parameter("@CoUsuEli", c.CoUsuarioLogin)
            };
            var result = access.ExecuteScalar<int>(
                "USP_CORRELATIVO_DELETEBYID"
                , ref parm
                );
            return result;
        }

        public IEnumerable<CorrelativoModel> GetAll(CorrelativoModel c)
        {
            var parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa ),
                 new Parameter("@CoLocal", c.CoLocal ),
                 new Parameter("@CoTipoDocumento", c.CoTipoDocumento ),
                 new Parameter("@CoEstReg", c.CoEstReg )
            };
            var result = access.ExecuteReader<CorrelativoModel>(
                "USP_CORRELATIVO_SELALL"
                , ref parm
                );
            return result;
        }
        //  CorrelativoModel (CorrelativoModel c);

        public IEnumerable<CorrelativoModel> GetByLocalAndDocumento(CorrelativoModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoLocal", c.CoLocal),
                new Parameter("@CoTipoDocumento", c.CoTipoDocumento)
            };
            var result = access.ExecuteReader<CorrelativoModel>(
               "Usp_Correlativo_SelByLocalAndDocumento"
               , ref parm
               );
            return result;
        }

        public CorrelativoModel GetById(CorrelativoModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoCorrelativo", c.CoCorrelativo )
            };
            var result = access.ExecuteReader<CorrelativoModel>(
               "USP_CORRELATIVO_SELBYID"
               , ref parm
               ).FirstOrDefault();
            return result;
        }

        public CorrelativoData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Facturacion);
        }
        public void Dispose() => access.Dispose();

    }
}