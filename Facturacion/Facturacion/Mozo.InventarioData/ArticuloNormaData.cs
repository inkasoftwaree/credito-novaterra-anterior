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
    public class ArticuloNormaData : IDisposable
    {
        BaseData access;
        public int Insert(ArticuloNormaModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoSegmentoGrupo", c.CoSegmentoGrupo ),
                new Parameter("@CoSegmento", c.CoSegmento ),
                new Parameter("@CoFamilia", c.CoFamilia ),
                new Parameter("@CoClase", c.CoClase ),
                new Parameter("@CoArticuloNorma", c.CoArticuloNorma ),
                new Parameter("@NoArticuloNorma", c.NoArticuloNorma ),
                new Parameter("@NoArticuloNormaSimple", c.NoArticuloNormaSimple ),
                new Parameter("@CoSunat", c.CoSunat ),
                new Parameter("@CoUsuCre", c.CoUsuarioLogin )
            };
            var result = access.ExecuteScalar<int>(
            "USP_ARTICULONORMA_INSERT"
            , ref parm
            );
            return result;
        }

        public int Update(ArticuloNormaModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoSegmentoGrupo", c.CoSegmentoGrupo ),
                new Parameter("@CoSegmento", c.CoSegmento ),
                new Parameter("@CoFamilia", c.CoFamilia ),
                new Parameter("@CoClase", c.CoClase ),
                new Parameter("@CoArticuloNorma", c.CoArticuloNorma ),
                new Parameter("@NoArticuloNorma", c.NoArticuloNorma ),
                new Parameter("@NoArticuloNormaSimple", c.NoArticuloNormaSimple ),
                new Parameter("@CoSunat", c.CoSunat ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };
            var result = access.ExecuteScalar<int>(
            "USP_ARTICULONORMA_UPDATE"
            , ref parm
            );
            return result;
        }

        public int UpdateGeneral(ArticuloNormaModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoArticuloNorma", c.CoArticuloNorma ),
                new Parameter("@NoArticuloNormaSimple", c.NoArticuloNormaSimple ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };
            var result = access.ExecuteScalar<int>(
            "USP_ARTICULONORMA_UPDATEGENERAL"
            , ref parm
            );
            return result;
        }
        public int UpdateState(ArticuloNormaModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoArticuloNorma", c.CoArticuloNorma),
                new Parameter("@CoEstReg", c.CoEstReg),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin)
            };

            var result = access.ExecuteScalar<int>(
            "USP_ARTICULONORMA_UPDATESTATE"
            , ref parm
            );
            return result;

        }

        public int Delete(ArticuloNormaModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoArticuloNorma", c.CoArticuloNorma ),
                new Parameter("@CoUsuEli", c.CoUsuarioLogin)
            };
            var result = access.ExecuteScalar<int>(
            "USP_ARTICULONORMA_DELETEBYID"
            , ref parm
            );
            return result;
        }

        public IEnumerable<ArticuloNormaModel> GetAll(ArticuloNormaModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.Filter.CoEmpresa ),
                new Parameter("@CoSegmentoGrupo", c.Filter.CoSegmentoGrupo),
                new Parameter("@CoSegmento", c.Filter.CoSegmento),
                new Parameter("@CoFamilia", c.Filter.CoFamilia),
                new Parameter("@CoClase", c.Filter.CoClase),
                new Parameter("@NoInputSearch", c.Filter.NoInputSearch)

            };
            var result = access.ExecuteReader<ArticuloNormaModel>(
            "USP_ARTICULONORMA_SELALL"
            , ref parm
            );
            return result;
        }
        public IEnumerable<ArticuloNormaModel> GetAllActivo(ArticuloNormaModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoSegmentoGrupo", c.Filter.CoSegmentoGrupo),
                new Parameter("@CoSegmento", c.Filter.CoSegmento),
                new Parameter("@CoFamilia", c.Filter.CoFamilia),
                new Parameter("@CoClase", c.Filter.CoClase),
                new Parameter("@NoInputSearch", c.Filter.NoInputSearch)
            };
            var result = access.ExecuteReader<ArticuloNormaModel>(
            "USP_ARTICULONORMA_SELALLACTIVO"
            , ref parm
            );
            return result;
        }
        public ArticuloNormaModel GetById(ArticuloNormaModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoArticuloNorma", c.CoArticuloNorma ),
            };
            try
            {
                var result = access.ExecuteReader<ArticuloNormaModel>(
                "USP_ARTICULONORMA_SELBYID"
                , ref parm
                ).FirstOrDefault();
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public ArticuloNormaData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Inventario);
        }
        public void Dispose() => access.Dispose();
    }
}