using Mozo.Comun.Data;
using Mozo.Comun.Helper.Enu;
using Mozo.Model.Empresa;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	14/11/2022	Created
///</history>
namespace Mozo.EmpresaData
{
    public class EstadisticaData : IDisposable
    {
        BaseData access;
        public int Insert(EstadisticaModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoEstadistica", c.CoEstadistica ),
                new Parameter("@CoGrupo", c.CoGrupo ),
                new Parameter("@NoVariable", c.NoVariable ),
                new Parameter("@NuValor", c.NuValor ),
                new Parameter("@CoUsuCre", c.CoUsuarioLogin )
            };
            var result = access.ExecuteScalar<int>(
            "USP_ESTADISTICA_INSERT"
            , ref parm
            );
            return result;
        }

        public int Update(EstadisticaModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoEstadistica", c.CoEstadistica ),
                new Parameter("@CoGrupo", c.CoGrupo ),
                new Parameter("@NoVariable", c.NoVariable ),
                new Parameter("@NuValor", c.NuValor ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };
            var result = access.ExecuteScalar<int>(
            "USP_ESTADISTICA_UPDATE"
            , ref parm
            );
            return result;
        }


        public int UpdateState(EstadisticaModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoEstadistica", c.CoEstadistica ),
                new Parameter("@CoEstReg", c.CoEstReg ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin)
                };

            var result = access.ExecuteScalar<int>(
            "USP_ESTADISTICA_UPDATESTATE"
            , ref parm
            );
            return result;

        }

        public int Delete(EstadisticaModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoEstadistica", c.CoEstadistica ),
                new Parameter("@CoUsuEli", c.CoUsuarioLogin)
            };
            var result = access.ExecuteScalar<int>(
            "USP_ESTADISTICA_DELETEBYID"
            , ref parm
            );
            return result;
        }

        public IEnumerable<EstadisticaModel> GetAll(EstadisticaModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@PageSize", c.PageSize),
                new Parameter("@PageIndex", c.PageIndex)
            };
            var result = access.ExecuteReader<EstadisticaModel>(
            "USP_ESTADISTICA_SELALL"
            , ref parm
            );
            return result;
        }

        public EstadisticaModel GetById(EstadisticaModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoEstadistica", c.CoEstadistica ),
            };
            try
            {
                var result = access.ExecuteReader<EstadisticaModel>(
                "USP_ESTADISTICA_SELBYID"
                , ref parm
                ).FirstOrDefault();
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public EstadisticaData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Empresa);
        }
        public void Dispose() => access.Dispose();
    }
}