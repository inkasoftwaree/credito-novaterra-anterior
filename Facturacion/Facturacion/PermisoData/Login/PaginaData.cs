using Mozo.Comun.Data;
using Mozo.Comun.Helper.Enu;
using Mozo.Model.Seguridad;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	16/11/2018	Created
///</history>
namespace Mozo.SeguridadData.Login
{
    public class PaginaData : IDisposable
    {
        BaseData access;
        public IEnumerable<PaginaModel> GetAllPagina(PaginaModel c)
        {
            Parameter[] parm =
            {
            new("@CoEmpresa", c.CoEmpresa),
            new("@CoModulo", c.CoModulo),
            new("@CoPersona", c.CoPersona)
        };

            var r = access.ExecuteReader<PaginaModel>(
                "USP_PAGINA_SELALL"
                , ref parm
            );
            return r;
        }

        public IEnumerable<SubPaginaModel> GetAllSubPagina(SubPaginaModel c)
        {
            Parameter[] parm =
            {
            new("@CoEmpresa", c.CoEmpresa),
            new("@CoModulo", c.CoModulo),
            new("@CoPersona", c.CoPersona)
        };

            var r = access.ExecuteReader<SubPaginaModel>(
                "USP_SUBPAGINA_SELALL"
                , ref parm
            );
            return r;
        }

        public IEnumerable<PaginaFlotanteModel> GetAllPaginaFlotante(PaginaFlotanteModel c)
        {
            Parameter[] parm =
            {
            new("@CoEmpresa", c.CoEmpresa),
            new("@CoModulo", c.CoModulo),
            new("@CoPersona", c.CoPersona)
        };

            var r = access.ExecuteReader<PaginaFlotanteModel>(
                "USP_PAGINAFLOTANTE_SELALL"
                , ref parm
            );
            return r;
        }


        public IEnumerable<ServicioWebModel> GetAllServicioWeb(ServicioWebModel c)
        {
            Parameter[] parm =
            {
            new("@CoEmpresa", c.CoEmpresa),
            new("@CoModulo", c.CoModulo),
            new("@CoPersona", c.CoPersona)
        };
            var r = access.ExecuteReader<ServicioWebModel>(
                "USP_SERVICIOWEB_SELALL"
                , ref parm
            );
            return r;
        }


        public PaginaData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Login);
        }
        public void Dispose() => access.Dispose();

    }
}