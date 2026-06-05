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
    public class FamiliaData : IDisposable
    {
        BaseData access;
        public int Insert(FamiliaModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoSegmentoGrupo", c.CoSegmentoGrupo ),
                new Parameter("@CoSegmento", c.CoSegmento ),
                new Parameter("@CoFamilia", c.CoFamilia ),
                new Parameter("@NoFamilia", c.NoFamilia ),
                new Parameter("@CoSunat", c.CoSunat ),
                new Parameter("@NoFamiliaSimple", c.NoFamiliaSimple ),
                new Parameter("@CoUsuCre", c.CoUsuarioLogin )
            };
            var result = access.ExecuteScalar<int>(
            "USP_FAMILIA_INSERT"
            , ref parm
            );
            return result;
        }

        public int Update(FamiliaModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoSegmentoGrupo", c.CoSegmentoGrupo ),
                new Parameter("@CoSegmento", c.CoSegmento ),
                new Parameter("@CoFamilia", c.CoFamilia ),
                new Parameter("@NoFamilia", c.NoFamilia ),
                new Parameter("@CoSunat", c.CoSunat ),
                new Parameter("@NoFamiliaSimple", c.NoFamiliaSimple ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };
            var result = access.ExecuteScalar<int>(
            "USP_FAMILIA_UPDATE"
            , ref parm
            );
            return result;
        }

        public int UpdateGeneral(FamiliaModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoFamilia", c.CoFamilia ),
                new Parameter("@NoFamiliaSimple", c.NoFamiliaSimple ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };
            var result = access.ExecuteScalar<int>(
            "USP_FAMILIA_UPDATEGENERAL"
            , ref parm
            );
            return result;
        }

        public int UpdateState(FamiliaModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoFamilia", c.CoFamilia),
                new Parameter("@CoEstReg", c.CoEstReg),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin)
            };

            var result = access.ExecuteScalar<int>(
            "USP_FAMILIA_UPDATESTATE"
            , ref parm
            );
            return result;

        }


        public int Delete(FamiliaModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoFamilia", c.CoFamilia ),
                new Parameter("@CoUsuEli", c.CoUsuarioLogin)
            };
            var result = access.ExecuteScalar<int>(
            "USP_FAMILIA_DELETEBYID"
            , ref parm
            );
            return result;
        }

        public IEnumerable<FamiliaModel> GetAll(FamiliaModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.Filter.CoEmpresa ),
                new Parameter("@CoSegmentoGrupo", c.Filter.CoSegmentoGrupo),
                new Parameter("@CoSegmento", c.Filter.CoSegmento),
                new Parameter("@NoInputSearch", c.Filter.NoInputSearch),
                new Parameter("@CoEstReg", c.Filter.CoEstReg)
            };
            var result = access.ExecuteReader<FamiliaModel>(
            "USP_FAMILIA_SELALL"
            , ref parm
            );
            return result;
        }

        public IEnumerable<FamiliaModel> GetAllActivo(FamiliaModel c)
        {
            var parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.Filter.CoEmpresa ),
                new Parameter("@CoSegmentoGrupo", c.Filter.CoSegmentoGrupo),
                new Parameter("@CoSegmento", c.Filter.CoSegmento),
                new Parameter("@NoInputSearch", c.Filter.NoInputSearch)
            };
            var result = access.ExecuteReader<FamiliaModel>(
            "USP_FAMILIA_SELALLACTIVO"
            , ref parm
            );
            return result;
        }

        public FamiliaModel GetById(FamiliaModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoFamilia", c.CoFamilia )
            };
            try
            {
                var result = access.ExecuteReader<FamiliaModel>(
                "USP_FAMILIA_SELBYID"
                , ref parm
                ).FirstOrDefault();
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public FamiliaData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Inventario);
        }
        public void Dispose() => access.Dispose();
    }
}