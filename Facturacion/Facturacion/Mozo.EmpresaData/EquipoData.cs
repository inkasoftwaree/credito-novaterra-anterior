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
    public class EquipoData : IDisposable
    {
        BaseData access;
        public int Insert(EquipoModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoEquipo", c.CoEquipo ),
                new Parameter("@CoPersona", c.CoPersona ),
                new Parameter("@NoExtracto", c.NoExtracto ),
                new Parameter("@CoUsuCre", c.CoUsuarioLogin )
            };
            var result = access.ExecuteScalar<int>(
            "USP_EQUIPO_INSERT"
            , ref parm
            );
            return result;
        }

        public int Update(EquipoModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoEquipo", c.CoEquipo ),
                new Parameter("@CoPersona", c.CoPersona ),
                new Parameter("@NoExtracto", c.NoExtracto ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };
            var result = access.ExecuteScalar<int>(
            "USP_EQUIPO_UPDATE"
            , ref parm
            );
            return result;
        }

        public int UpdateState(EquipoModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoEquipo", c.CoEquipo ),
                new Parameter("@CoEstReg", c.CoEstReg ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin)
                };

            var result = access.ExecuteScalar<int>(
            "USP_EQUIPO_UPDATESTATE"
            , ref parm
            );
            return result;

        }

        public int Delete(EquipoModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoEquipo", c.CoEquipo ),
                new Parameter("@CoUsuEli", c.CoUsuarioLogin)
            };
            var result = access.ExecuteScalar<int>(
            "USP_EQUIPO_DELETEBYID"
            , ref parm
            );
            return result;
        }

        public IEnumerable<EquipoModel> GetAll(EquipoModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@PageSize", c.PageSize),
                new Parameter("@PageIndex", c.PageIndex)
            };
            var result = access.ExecuteReader<EquipoModel>(
            "USP_EQUIPO_SELALL"
            , ref parm
            );
            return result;
        }

        public EquipoModel GetById(EquipoModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoEquipo", c.CoEquipo )
            };
            try
            {
                var result = access.ExecuteReader<EquipoModel>(
                "USP_EQUIPO_SELBYID"
                , ref parm
                ).FirstOrDefault();
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public EquipoData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Empresa);
        }
        public void Dispose() => access.Dispose();
    }
}