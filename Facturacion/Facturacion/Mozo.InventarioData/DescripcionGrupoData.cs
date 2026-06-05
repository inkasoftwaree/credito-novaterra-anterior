using Mozo.Comun.Data;
using Mozo.Comun.Helper.Enu;
using Mozo.Model.Inventario;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	14/11/2022	Created
///</history>
namespace Mozo.InventarioData
{
    public class DescripcionGrupoData : IDisposable
    {
        BaseData access;
        public int Insert(DescripcionGrupoModel c)
        {
            var parm = new Parameter[] {
            new Parameter("@CoEmpresa", c.CoEmpresa ),
            new Parameter("@CoDescripcionGrupo", c.CoDescripcionGrupo ),
            new Parameter("@CoTipo", c.CoTipo ),
            new Parameter("@CoFamilia", c.CoFamilia ),
            new Parameter("@NuOrden", c.NuOrden ),
            new Parameter("@NoGrupo", c.NoGrupo ),
            new Parameter("@CoUsuCre", c.CoUsuarioLogin )
        };
            var result = access.ExecuteScalar<int>(
            "USP_DESCRIPCIONGRUPO_INSERT"
            , ref parm
            );
            return result;
        }

        public int Update(DescripcionGrupoModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoDescripcionGrupo", c.CoDescripcionGrupo ),
                new Parameter("@CoTipo", c.CoTipo ),
                new Parameter("@CoFamilia", c.CoFamilia ),
                new Parameter("@NuOrden", c.NuOrden ),
                new Parameter("@NoGrupo", c.NoGrupo ),

                new Parameter("@CoUsuMod", c.CoUsuarioLogin )
              };
            var result = access.ExecuteScalar<int>(
            "inventario.USP_DESCRIPCIONGRUPO_UPDATE"
            , ref parm
            );
            return result;
        }

        public int Delete(DescripcionGrupoModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoDescripcionGrupo", c.CoDescripcionGrupo ),
                new Parameter("@CoUsuEli", c.CoUsuarioLogin)
            };
            var result = access.ExecuteScalar<int>(
            "USP_DESCRIPCIONGRUPO_DELETEBYID"
            , ref parm
            );
            return result;
        }

        public IEnumerable<DescripcionGrupoModel> GetAll(DescripcionGrupoModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoFamilia", c.CoFamilia)
            };
            var result = access.ExecuteReader<DescripcionGrupoModel>(
            "USP_DESCRIPCIONGRUPO_SELALL"
            , ref parm
            );
            return result;
        }

        public DescripcionGrupoModel GetById(DescripcionGrupoModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoDescripcionGrupo", c.CoDescripcionGrupo ),
            };
            try
            {
                var result = access.ExecuteReader<DescripcionGrupoModel>(
                "USP_DESCRIPCIONGRUPO_SELBYID"
                , ref parm
                ).FirstOrDefault();
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DescripcionGrupoModel GetOrdenNext(DescripcionGrupoModel c)
        {
            Parameter[] pr =  {
                 new ("@CoEmpresa", c.CoEmpresa),
                 new ("@CoFamilia", c.CoFamilia),
                 new ("@CoTipo", c.CoTipo)
                };
            try
            {
                DescripcionGrupoModel i = access.ExecuteReader<DescripcionGrupoModel>(
                "USP_DESCRIPCIONGRUPO_SELORDENNEXT"
                , ref pr
                ).FirstOrDefault();
                return i;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int UpdateState(DescripcionGrupoModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoDescripcionGrupo", c.CoDescripcionGrupo),
                new Parameter("@CoEstReg", c.CoEstReg),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin)
            };

            var result = access.ExecuteScalar<int>(
            "USP_DESCRIPCIONGRUPO_UPDATESTATE"
            , ref parm
            );
            return result;

        }

        public IEnumerable<DescripcionGrupoModel> GetAllActive(DescripcionGrupoModel c)
        {
            Parameter[] parm = new[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa ),
                  new Parameter("@CoFamilia", c.CoFamilia)
            };
            try
            {
                var result = access.ExecuteReader<DescripcionGrupoModel>(
                "USP_DESCRIPCIONGRUPO_SELALLACTIVE"
                , ref parm
                );
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DescripcionGrupoData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Inventario);
        }
        public void Dispose() => access.Dispose();
    }
}