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
    public class ArticuloDescripcionData : IDisposable
    {
        BaseData access;
        public int Insert(ArticuloDescripcionModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoArticuloDescripcion", c.CoArticuloDescripcion ),
                new Parameter("@CoArticulo", c.CoArticulo ),
                new Parameter("@CoDescripcion", c.CoDescripcion ),
                new Parameter("@NoArticuloDescripcion", c.NoArticuloDescripcion ),
                new Parameter("@CoUsuCre", c.CoUsuarioLogin )
            };
            var result = access.ExecuteScalar<int>(
            "USP_ARTICULODESCRIPCION_INSERT"
            , ref parm
            );
            return result;
        }

        public int Update(ArticuloDescripcionModel c)
        {
            Parameter[] parm = new Parameter[] {
            new Parameter("@CoEmpresa", c.CoEmpresa ),
            new Parameter("@CoArticuloDescripcion", c.CoArticuloDescripcion ),
            new Parameter("@CoArticulo", c.CoArticulo ),
            new Parameter("@CoDescripcion", c.CoDescripcion ),
            new Parameter("@NoArticuloDescripcion", c.NoArticuloDescripcion ),
            new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };
            var result = access.ExecuteScalar<int>(
            "USP_ARTICULODESCRIPCION_UPDATE"
            , ref parm
            );
            return result;
        }

        public int Delete(ArticuloDescripcionModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoArticuloDescripcion", c.CoArticuloDescripcion ),
                new Parameter("@CoUsuEli", c.CoUsuarioLogin)
            };
            var result = access.ExecuteScalar<int>(
            "USP_ARTICULODESCRIPCION_DELETEBYID"
            , ref parm
            );
            return result;
        }

        public IEnumerable<ArticuloDescripcionModel> GetAll(ArticuloDescripcionModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoArticulo", c.CoArticulo),
                new Parameter("@CoFamilia", c.CoFamilia)
                };
            var result = access.ExecuteReader<ArticuloDescripcionModel>(
            "USP_ARTICULODESCRIPCION_SELALL"
            , ref parm
            );
            return result;
        }

        public IEnumerable<ArticuloDescripcionModel> GetAllActive(ArticuloDescripcionModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoArticulo", c.CoArticulo),
                new Parameter("@CoFamilia", c.CoFamilia)
                };
            var result = access.ExecuteReader<ArticuloDescripcionModel>(
            "USP_ARTICULODESCRIPCION_SELALLACTIVE"
            , ref parm
            );
            return result;
        }


        public int UpdateState(ArticuloDescripcionModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoArticuloDescripcion", c.CoArticuloDescripcion),
                new Parameter("@CoEstReg", c.CoEstReg),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin)
            };

            var result = access.ExecuteScalar<int>(
                "USP_ARTICULODESCRIPCION_UPDATESTATE"
                , ref parm
            );
            return result;

        }

        public ArticuloDescripcionModel GetById(ArticuloDescripcionModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoArticuloDescripcion", c.CoArticuloDescripcion )
            };
            try
            {
                var result = access.ExecuteReader<ArticuloDescripcionModel>(
                "USP_ARTICULODESCRIPCION_SELBYID"
                , ref parm
                ).FirstOrDefault();
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public ArticuloDescripcionData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Inventario);
        }
        public void Dispose() => access.Dispose();
    }
}