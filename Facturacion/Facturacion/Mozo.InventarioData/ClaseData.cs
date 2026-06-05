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
    public class ClaseData : IDisposable
    {
        BaseData access;
        public int Insert(ClaseModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoSegmentoGrupo", c.CoSegmentoGrupo ),
                new Parameter("@CoSegmento", c.CoSegmento ),
                new Parameter("@CoFamilia", c.CoFamilia ),
                new Parameter("@CoClase", c.CoClase ),
                new Parameter("@NoClase", c.NoClase ),
                new Parameter("@CoSunat", c.CoSunat ),
                new Parameter("@NoClaseSimple", c.NoClaseSimple ),
                new Parameter("@CoUsuCre", c.CoUsuarioLogin )
            };
            var result = access.ExecuteScalar<int>(
            "USP_CLASE_INSERT"
            , ref parm
            );
            return result;
        }

        public int Update(ClaseModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoSegmentoGrupo", c.CoSegmentoGrupo ),
                new Parameter("@CoSegmento", c.CoSegmento ),
                new Parameter("@CoFamilia", c.CoFamilia ),
                new Parameter("@CoClase", c.CoClase ),
                new Parameter("@NoClase", c.NoClase ),
                new Parameter("@CoSunat", c.CoSunat ),
                new Parameter("@NoClaseSimple", c.NoClaseSimple ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };
            var result = access.ExecuteScalar<int>(
            "USP_CLASE_UPDATE"
            , ref parm
            );
            return result;
        }

        public int UpdateGeneral(ClaseModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoClase", c.CoClase ),
                new Parameter("@NoClaseSimple", c.NoClaseSimple ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };
            var result = access.ExecuteScalar<int>(
            "USP_CLASE_UPDATEGENERAL"
            , ref parm
            );
            return result;
        }

        public int UpdateState(ClaseModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoClase", c.CoClase),
                new Parameter("@CoEstReg", c.CoEstReg),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin)
            };

            var result = access.ExecuteScalar<int>(
            "USP_CLASE_UPDATESTATE"
            , ref parm
            );
            return result;

        }
        public int Delete(ClaseModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoClase", c.CoClase ),
                new Parameter("@CoUsuEli", c.CoUsuarioLogin)
            };
            var result = access.ExecuteScalar<int>(
            "USP_CLASE_DELETEBYID"
            , ref parm
            );
            return result;
        }

        public IEnumerable<ClaseModel> GetAll(ClaseModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.Filter.CoEmpresa ),
                new Parameter("@CoSegmentoGrupo", c.Filter.CoSegmentoGrupo),
                new Parameter("@CoSegmento", c.Filter.CoSegmento),
                new Parameter("@CoFamilia", c.Filter.CoFamilia),
                new Parameter("@NoInputSearch", c.Filter.NoInputSearch)
            };
            var result = access.ExecuteReader<ClaseModel>(
            "USP_CLASE_SELALL"
            , ref parm
            );
            return result;
        }

        public IEnumerable<ClaseModel> GetAllActivo(ClaseModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoSegmentoGrupo", c.Filter.CoSegmentoGrupo),
                new Parameter("@CoSegmento", c.Filter.CoSegmento),
                new Parameter("@CoFamilia", c.Filter.CoFamilia),
                new Parameter("@NoInputSearch", c.Filter.NoInputSearch)
            };
            var result = access.ExecuteReader<ClaseModel>(
            "USP_CLASE_SELALLACTIVO"
            , ref parm
            );
            return result;
        }

        public ClaseModel GetById(ClaseModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoClase", c.CoClase ),
            };
            try
            {
                var result = access.ExecuteReader<ClaseModel>(
                "USP_CLASE_SELBYID"
                , ref parm
                ).FirstOrDefault();
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public ClaseData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Inventario);
        }
        public void Dispose() => access.Dispose();
    }
}