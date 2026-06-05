using Mozo.Comun.Data;
using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.Model.Rrhh;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	16/11/2021	Created
///</history>
namespace Mozo.RrhhData
{
    public partial class ContratoData : IDisposable
    {

        //[JsonPropertyName("FlComisionistaVenta")] public int? FlComisionistaVenta { get; set; }
        //[JsonPropertyName("SsMonto1")] public decimal? SsMonto1 { get; set; }
        //[JsonPropertyName("SsMonto2")] public decimal? SsMonto2 { get; set; }


        BaseData access;
        public int Insert(ContratoModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoContrato", c.CoContrato ),
                new Parameter("@CoPerfil", c.CoPerfil ),
                new Parameter("@CoPersona", c.CoPersona ),
                new Parameter("@FeContrato", c.FeContrato.FechaBd() ),
                new Parameter("@FeInicio", c.FeInicio.FechaBd() ),
                new Parameter("@FeFinal", c.FeFinal.FechaBd() ),
                new Parameter("@SsMontoBruto", c.SsMontoBruto ),
                new Parameter("@TxDescripcion", c.TxDescripcion ),

                new Parameter("@FlComisionistaVenta", c.FlComisionistaVenta ),
                new Parameter("@SsMonto1", c.SsMonto1 ),
                new Parameter("@SsMonto2", c.SsMonto2 ),

                new Parameter("@CoUsuCre", c.CoUsuarioLogin )
                };
            var result = access.ExecuteScalar<int>(
            "USP_CONTRATO_INSERT"
            , ref parm
            );
            return result;
        }

        public int Update(ContratoModel c)
        {
            Parameter[] parm = new Parameter[] {
             new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoContrato", c.CoContrato ),
                   new Parameter("@CoPerfil", c.CoPerfil ),
                new Parameter("@CoPersona", c.CoPersona ),
                new Parameter("@FeContrato", c.FeContrato.FechaBd() ),
                 new Parameter("@FeInicio", c.FeInicio.FechaBd() ),
                new Parameter("@FeFinal", c.FeFinal.FechaBd() ),
                new Parameter("@SsMontoBruto", c.SsMontoBruto ),
                new Parameter("@TxDescripcion", c.TxDescripcion ),
                 new Parameter("@FlComisionistaVenta", c.FlComisionistaVenta ),
                new Parameter("@SsMonto1", c.SsMonto1 ),
                new Parameter("@SsMonto2", c.SsMonto2 ),

                new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };
            var result = access.ExecuteScalar<int>(
            "USP_CONTRATO_UPDATE"
            , ref parm
            );
            return result;
        }

        public int UpdateState(ContratoModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoContrato", c.CoContrato ),
                new Parameter("@CoEstReg", c.CoEstReg ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };
            var result = access.ExecuteScalar<int>(
            "USP_CONTRATO_UPDATESTATE"
            , ref parm
            );
            return result;
        }


        public int Delete(ContratoModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoContrato", c.CoContrato ),
                new Parameter("@CoUsuEli", c.CoUsuarioLogin)
            };
            var result = access.ExecuteScalar<int>(
            "USP_CONTRATO_DELETEBYID"
            , ref parm
            );
            return result;
        }

        public IEnumerable<ContratoModel> GetAll(ContratoModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoPersona", c.CoPersona )
            };
            var result = access.ExecuteReader<ContratoModel>(
            "USP_CONTRATO_SELALL"
            , ref parm
            );
            return result;
        }



        public ContratoModel GetById(ContratoModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoContrato", c.CoContrato )
            };
            try
            {
                var result = access.ExecuteReader<ContratoModel>(
                "USP_CONTRATO_SELBYID"
                , ref parm
                ).FirstOrDefault();
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public ContratoModel GetByPersona(ContratoModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoPersona", c.CoPersona )
            };
            try
            {
                var result = access.ExecuteReader<ContratoModel>(
                "USP_CONTRATO_SELBYPERSONA"
                , ref parm
                ).FirstOrDefault();
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public ContratoData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Rrhh);
        }
        public void Dispose() => access.Dispose();
    }
}