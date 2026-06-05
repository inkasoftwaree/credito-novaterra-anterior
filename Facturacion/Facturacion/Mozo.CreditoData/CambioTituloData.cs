using Mozo.Comun.Data;
using Mozo.Comun.Helper.Enu;
using Mozo.Model.Urbano;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	02/03/2022	Created
///</history>
namespace Mozo.CreditoData
{
    public partial class CambioTituloData : IDisposable
    {
        BaseData access;
        public int Insert(CambioTituloModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoProyecto", c.CoProyecto ),
                new Parameter("@CoCredito", c.CoCredito ),
                new Parameter("@CoCambioTitulo", c.CoCambioTitulo ),
                new Parameter("@CoClienteDespues", c.CoClienteDespues ),
                new Parameter("@CoUsuCre", c.CoUsuarioLogin )
            };
            var result = access.ExecuteScalar<int>(
            "USP_CAMBIOTITULO_INSERT"
            , ref parm
            );
            return result;
        }

        //        public int Update(CambioTituloModel c)
        //        {
        //            var parm = new Parameter[] {
        //new Parameter("@CoEmpresa", c.CoEmpresa ),
        //new Parameter("@CoProyecto", c.CoProyecto ),
        //new Parameter("@CoEtapa", c.CoEtapa ),
        //new Parameter("@CoCredito", c.CoCredito ),
        //new Parameter("@CoCambioTitulo", c.CoCambioTitulo ),
        //new Parameter("@CoCliente", c.CoCliente ),
        //new Parameter("@CoDocumentoTributario", c.CoDocumentoTributario ),
        //new Parameter("@FeDocumento", c.FeDocumento ),
        //new Parameter("@NuDocumento", c.NuDocumento ),

        //new Parameter("@CoUsuMod", c.CoUsuMod )
        //};
        //            var result = access.ExecuteScalar<int>(
        //            "USP_CAMBIOTITULO_UPDATE"
        //            , ref parm
        //            );
        //            return result;
        //        }

        public int Delete(CambioTituloModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoCambioTitulo", c.CoCambioTitulo ),
                new Parameter("@CoUsuEli", c.CoUsuarioLogin)
            };
            var result = access.ExecuteScalar<int>(
            "USP_CAMBIOTITULO_DELETEBYID"
            , ref parm
            );
            return result;
        }

        public IEnumerable<CambioTituloModel> GetAll(CambioTituloModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoCredito", c.CoCredito)
            };
            var result = access.ExecuteReader<CambioTituloModel>(
            "USP_CAMBIOTITULO_SELALL"
            , ref parm
            );
            return result;
        }

        public CambioTituloModel GetById(CambioTituloModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoCambioTitulo", c.CoCambioTitulo ),
            };
            try
            {
                var result = access.ExecuteReader<CambioTituloModel>(
                "USP_CAMBIOTITULO_SELBYID"
                , ref parm
                ).FirstOrDefault();
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public CambioTituloData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Urbano);
        }
        public void Dispose() => access.Dispose();

    }
}