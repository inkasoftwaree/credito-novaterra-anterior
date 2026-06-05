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
    public class ArticuloStockData : IDisposable
    {
        BaseData access;
        public int Insert(ArticuloStockModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoArticuloStock", c.CoArticuloStock ),
                new Parameter("@CoArticulo", c.CoArticulo ),
                 new Parameter("@CoLocal", c.CoLocal ),
                new Parameter("@CoAlmacen", c.CoAlmacen ),
                new Parameter("@QtInicial", c.QtInicial ),
                new Parameter("@QtMaxima", c.QtMaxima ),
                new Parameter("@QtMinima", c.QtMinima ),
                  new Parameter("@FlDefault", c.FlDefault ),
                new Parameter("@CoUsuCre", c.CoUsuarioLogin )
            };
            try
            {
                var result = access.ExecuteScalar<int>(
                "USP_ARTICULOSTOCK_INSERT"
                , ref parm
                );
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int Update(ArticuloStockModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoArticuloStock", c.CoArticuloStock ),
                new Parameter("@CoArticulo", c.CoArticulo ),
                 new Parameter("@CoLocal", c.CoLocal ),
                new Parameter("@CoAlmacen", c.CoAlmacen ),
                new Parameter("@QtInicial", c.QtInicial ),
                new Parameter("@QtMaxima", c.QtMaxima ),
                new Parameter("@QtMinima", c.QtMinima ),
                new Parameter("@FlDefault", c.FlDefault ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };
            try
            {
                var result = access.ExecuteScalar<int>(
                "USP_ARTICULOSTOCK_UPDATE"
                , ref parm
                );
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int Delete(ArticuloStockModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoArticuloStock", c.CoArticuloStock),
                new Parameter("@CoUsuEli", c.CoUsuarioLogin)
            };
            try
            {
                var result = access.ExecuteScalar<int>(
                "USP_ARTICULOSTOCK_DELETEBYID"
                , ref parm
                );
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public IEnumerable<ArticuloStockModel> GetAll(ArticuloStockModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoArticulo", c.CoArticulo)
            };
            try
            {
                var result = access.ExecuteReader<ArticuloStockModel>(
                "USP_ARTICULOSTOCK_SELALL"
                , ref parm
                );
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public IEnumerable<ArticuloStockModel> GetAllActive(ArticuloStockModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoArticulo", c.CoArticulo)
            };
            try
            {
                var result = access.ExecuteReader<ArticuloStockModel>(
                "USP_ARTICULOSTOCK_SELALLACTIVE"
                , ref parm
                );
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public ArticuloStockModel GetById(ArticuloStockModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoArticuloStock", c.CoArticuloStock )
            };
            try
            {
                var result = access.ExecuteReader<ArticuloStockModel>(
                "USP_ARTICULOSTOCK_SELBYID"
                , ref parm
                ).FirstOrDefault();
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public ArticuloStockData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Inventario);
        }
        public void Dispose() => access.Dispose();
    }
}