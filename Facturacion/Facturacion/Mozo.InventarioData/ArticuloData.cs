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
    public class ArticuloData : IDisposable
    {
        BaseData access;
        public int Insert(ArticuloModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoArticulo", c.CoArticulo ),
                new Parameter("@CoArticuloNorma", c.CoArticuloNorma ),
                new Parameter("@CoFamilia", c.CoFamilia ),
                new Parameter("@CoClase", c.CoClase ),
                new Parameter("@CoMarca", c.CoMarca ),
                new Parameter("@CoLaboratorio", c.CoLaboratorio ),
                new Parameter("@CoUnidadEntrada", c.CoUnidadEntrada ),
                new Parameter("@CoUnidadSalida", c.CoUnidadSalida ),
                new Parameter("@QtUnidadEntrada", c.QtUnidadEntrada ),
                new Parameter("@QtUnidadSalida", c.QtUnidadSalida ),
                new Parameter("@NoArticulo", c.NoArticulo ),
                new Parameter("@NoModelo", c.NoModelo ),
                new Parameter("@CoInterno", c.CoInterno ),
                new Parameter("@CoTributario", c.CoTributario ),
                new Parameter("@CoMoneda", c.CoMoneda ),
                new Parameter("@SsPrecioCompra", c.SsPrecioCompra ),
                new Parameter("@PqMargenMinimo", c.PqMargenMinimo ),
                new Parameter("@CoImpuesto", c.CoImpuesto ),
                new Parameter("@CoProveedorPrincipal", c.CoProveedorPrincipal ),
                new Parameter("@CoCuentaContable", c.CoCuentaContable ),
                new Parameter("@CoCuentaCostoVenta", c.CoCuentaCostoVenta ),
                new Parameter("@CoCuentaInventario", c.CoCuentaInventario ),
                new Parameter("@FlPadre", c.FlPadre ),
                new Parameter("@TxDescripcion", c.TxDescripcion ),
                new Parameter("@CoUsuCre", c.CoUsuarioLogin)
            };

            var result = access.ExecuteScalar<int>(
            "USP_ARTICULO_INSERT"
            , ref parm
            );
            return result;
        }

        public int Update(ArticuloModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoArticulo", c.CoArticulo ),
                new Parameter("@CoArticuloNorma", c.CoArticuloNorma ),
                new Parameter("@CoFamilia", c.CoFamilia ),
                new Parameter("@CoClase", c.CoClase ),
                new Parameter("@CoMarca", c.CoMarca ),
                new Parameter("@CoLaboratorio", c.CoLaboratorio ),
                new Parameter("@CoUnidadEntrada", c.CoUnidadEntrada ),
                new Parameter("@CoUnidadSalida", c.CoUnidadSalida ),
                new Parameter("@QtUnidadEntrada", c.QtUnidadEntrada ),
                new Parameter("@QtUnidadSalida", c.QtUnidadSalida ),
                new Parameter("@NoArticulo", c.NoArticulo ),
                new Parameter("@NoModelo", c.NoModelo ),
                new Parameter("@CoInterno", c.CoInterno ),
                new Parameter("@CoTributario", c.CoTributario ),
                new Parameter("@CoMoneda", c.CoMoneda ),
                new Parameter("@SsPrecioCompra", c.SsPrecioCompra ),
                new Parameter("@PqMargenMinimo", c.PqMargenMinimo ),
                new Parameter("@CoImpuesto", c.CoImpuesto ),
                new Parameter("@CoProveedorPrincipal", c.CoProveedorPrincipal ),
                new Parameter("@CoCuentaContable", c.CoCuentaContable ),
                new Parameter("@CoCuentaCostoVenta", c.CoCuentaCostoVenta ),
                new Parameter("@CoCuentaInventario", c.CoCuentaInventario ),
                new Parameter("@FlPadre", c.FlPadre ),
                new Parameter("@TxDescripcion", c.TxDescripcion ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin)
            };
            var result = access.ExecuteScalar<int>(
            "USP_ARTICULO_UPDATE"
            , ref parm
            );
            return result;
        }

        public int UpdateState(ArticuloModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoArticulo", c.CoArticulo),
                new Parameter("@CoEstReg", c.CoEstReg),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin)
            };

            var result = access.ExecuteScalar<int>(
            "USP_ARTICULO_UPDATESTATE"
            , ref parm
            );
            return result;

        }


        public int Delete(ArticuloModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoArticulo", c.CoArticulo ),
                new Parameter("@CoUsuEli", c.CoUsuarioLogin)
                };
            try
            {
                var result = access.ExecuteScalar<int>(
                "USP_ARTICULO_DELETEBYID"
                , ref parm
                );
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public IEnumerable<ArticuloModel> GetAll(ArticuloModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.Filter.CoEmpresa ),

                new Parameter("@CoSegmentoGrupo", c.Filter.CoSegmentoGrupo ),
                new Parameter("@CoSegmento", c.Filter.CoSegmento ),

                new Parameter("@CoFamilia", c.Filter.CoFamilia ),
                new Parameter("@CoClase", c.Filter.CoClase ),
                new Parameter("@CoArticuloNorma", c.Filter.CoArticuloNorma ),
                new Parameter("@CoProveedor", c.Filter.CoProveedor ),
                new Parameter("@CoMarca", c.Filter.CoMarca ),
                new Parameter("@NoInputSearch", c.Filter.NoInputSearch ),
                new Parameter("@PageSize", c.Filter.PageSize),
                new Parameter("@PageIndex", c.Filter.PageIndex)
            };
            try
            {
                var result = access.ExecuteReader<ArticuloModel>(
                "USP_ARTICULO_SELALL"
                , ref parm
                );
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public ArticuloModel GetById(ArticuloModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoArticulo", c.CoArticulo)
            };
            try
            {
                var result = access.ExecuteReader<ArticuloModel>(
                "USP_ARTICULO_SELBYID"
                , ref parm
                ).FirstOrDefault();
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int UpdatePrecioCompra(ArticuloModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoArticulo", c.CoArticulo ),
                 new Parameter("@SsPrecioCompra", c.SsPrecioCompra ),
                };
            try
            {
                var result = access.ExecuteScalar<int>(
                "USP_ARTICULO_UPDATEPRECIOCOMPRA"
                , ref parm
                );
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int UpdatePrecioVenta(ArticuloModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoArticulo", c.CoArticulo ),
                 new Parameter("@SsPrecioVenta", c.SsPrecioVenta ),
                };
            try
            {
                var result = access.ExecuteScalar<int>(
                "USP_ARTICULO_UPDATEPRECIOVENTA"
                , ref parm
                );
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public IEnumerable<ArticuloModel> GetAllByCompra(ArticuloModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.Filter.CoEmpresa),
                new Parameter("@CoSegmentoGrupo", c.Filter.CoSegmentoGrupo ),
                new Parameter("@CoSegmento", c.Filter.CoSegmento ),
                new Parameter("@CoFamilia", c.Filter.CoFamilia ),
                new Parameter("@CoClase", c.Filter.CoClase ),
                new Parameter("@CoMarca", c.Filter.CoMarca),
                new Parameter("@NoInputSearch", c.Filter.NoInputSearch ),
                   new Parameter("@CoCompra", c.Filter.CoCompra),
                       new Parameter("@CoArticulo", c.Filter.CoArticulo)
            };
            try
            {
                var result = access.ExecuteReader<ArticuloModel>(
                "USP_ARTICULO_SELALLBYCOMPRA"
                , ref parm
                );
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public IEnumerable<ArticuloModel> GetAllByVenta(ArticuloModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.Filter.CoEmpresa ),
                new Parameter("@CoSegmentoGrupo", c.Filter.CoSegmentoGrupo ),
                new Parameter("@CoSegmento", c.Filter.CoSegmento ),
                new Parameter("@CoFamilia", c.Filter.CoFamilia ),
                new Parameter("@CoClase", c.Filter.CoClase ),
                new Parameter("@CoMarca", c.Filter.CoMarca),
                new Parameter("@CoLocal", c.Filter.CoLocal),
                new Parameter("@CoAlmacen", c.Filter.CoAlmacen),
                new Parameter("@NoInputSearch", c.Filter.NoInputSearch),
                new Parameter("@CoVenta", c.Filter.CoVenta),
                new Parameter("@CoArticulo", c.Filter.CoArticulo)
            };
            try
            {
                var result = access.ExecuteReader<ArticuloModel>(
                "USP_ARTICULO_SELALLBYVENTA"
                , ref parm
                );
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public ArticuloData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Inventario);
        }
        public void Dispose() => access.Dispose();

    }
}