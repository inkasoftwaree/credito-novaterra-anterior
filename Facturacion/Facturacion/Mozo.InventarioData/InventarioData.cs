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
    public class InventarioData : IDisposable
    {
        BaseData access;
        public int Insert(InventarioVentaModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoInventarioCab", c.CoInventarioCab),
                new Parameter("@CoInventario", c.CoInventario),
                new Parameter("@NoSerie", c.NoSerie),
                new Parameter("@CoLocal", c.CoLocal),
                new Parameter("@CoAlmacen", c.CoAlmacen),
                new Parameter("@CoLote", c.CoLote),
                new Parameter("@CoUsuCre", c.CoUsuarioLogin)
            };
            try
            {
                var result = access.ExecuteScalar<int>(
                "USP_INVENTARIO_INSERT"
                , ref parm
                );
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }




        public InventarioVentaModel GetById(InventarioVentaModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoInventario", c.CoInventario )
            };
            try
            {
                var result = access.ExecuteReader<InventarioVentaModel>(
                "USP_INVENTARIO_SELBYID"
                , ref parm
                );
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int DeleteByCab(InventarioVentaModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoInventario", c.CoInventario)
            };
            try
            {
                var result = access.ExecuteScalar<int>(
                "USP_INVENTARIO_DELETEBYINVENTARIOCAB"
                , ref parm
                );
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int DeleteByLote(InventarioVentaModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoLote", c.CoLote)
            };
            try
            {
                var result = access.ExecuteScalar<int>(
                "USP_INVENTARIO_DELETEBYLOTE"
                , ref parm
                );
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public IEnumerable<InventarioVentaModel> GetAllKardexEntrada(InventarioVentaModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoArticulo", c.CoArticulo),
                new Parameter("@FeIngresoIni", c.FeIngresoIni),
                new Parameter("@FeIngresoFin", c.FeIngresoFin),
                new Parameter("@CoLocal", c.CoLocal),
                new Parameter("@CoAlmacen", c.CoAlmacen),

            };
            try
            {
                var result = access.ExecuteReader<InventarioVentaModel>(
                "USP_INVENTARIO_KARDEX_ENTRADA"
                , ref parm
                );
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public IEnumerable<InventarioVentaModel> GetAllKardexSalida(InventarioVentaModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoArticulo", c.CoArticulo),
                new Parameter("@FeIngresoIni", c.FeIngresoIni),
                new Parameter("@FeIngresoFin", c.FeIngresoFin),
                new Parameter("@CoLocal", c.CoLocal),
                new Parameter("@CoAlmacen", c.CoAlmacen),

            };
            try
            {
                var result = access.ExecuteReader<InventarioVentaModel>(
                "USP_INVENTARIO_KARDEX_SALIDA"
                , ref parm
                );
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public InventarioData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Inventario);
        }
        public void Dispose() => access.Dispose();
    }
}