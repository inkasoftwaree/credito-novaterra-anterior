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
    public class AlmacenData : IDisposable
    {
        BaseData access;
        public int Insert(AlmacenModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                 new Parameter("@CoLocal", c.CoLocal),
                new Parameter("@CoAlmacen", c.CoAlmacen ),
                new Parameter("@NoAlmacen", c.NoAlmacen ),
                new Parameter("@FlPrincipal", c.FlPrincipal ),
                new Parameter("@CoUsuCre", c.CoUsuarioLogin )
            };
            try
            {
                var result = access.ExecuteScalar<int>(
                "USP_ALMACEN_INSERT"
                , ref parm
                );
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int Update(AlmacenModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                   new Parameter("@CoLocal", c.CoLocal ),
                new Parameter("@CoAlmacen", c.CoAlmacen ),
                new Parameter("@NoAlmacen", c.NoAlmacen ),
                new Parameter("@FlPrincipal", c.FlPrincipal ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };
            try
            {
                var result = access.ExecuteScalar<int>(
                "USP_ALMACEN_UPDATE"
                , ref parm
                );
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int Delete(AlmacenModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoAlmacen", c.CoAlmacen ),
                new Parameter("@CoUsuEli", c.CoUsuarioLogin)
            };
            try
            {
                var result = access.ExecuteScalar<int>(
                "USP_ALMACEN_DELETEBYID"
                , ref parm
                );
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public IEnumerable<AlmacenModel> GetAll(AlmacenModel c)
        {
            Parameter[] parm = new[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa )
            };
            try
            {
                var result = access.ExecuteReader<AlmacenModel>(
                "USP_ALMACEN_SELALL"
                , ref parm
                );
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public AlmacenModel GetById(AlmacenModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoAlmacen", c.CoAlmacen ),
            };
            try
            {
                var result = access.ExecuteReader<AlmacenModel>(
                "USP_ALMACEN_SELBYID"
                , ref parm
                ).FirstOrDefault();
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int UpdateState(AlmacenModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoAlmacen", c.CoAlmacen ),
                new Parameter("@CoEstReg", c.CoEstReg ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin)
            };
            try
            {
                var result = access.ExecuteScalar<int>(
                "USP_ALMACEN_UPDATESTATE"
                , ref parm
                );
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public IEnumerable<AlmacenModel> GetAllActive(AlmacenModel c)
        {
            Parameter[] parm = new[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa )
            };
            try
            {
                var result = access.ExecuteReader<AlmacenModel>(
                "USP_ALMACEN_SELALLACTIVE"
                , ref parm
                );
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public IEnumerable<AlmacenModel> GetAllActiveByLocal(AlmacenModel c)
        {
            Parameter[] parm = new[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa ),
                   new Parameter("@CoLocal", c.CoLocal )
            };
            try
            {
                var result = access.ExecuteReader<AlmacenModel>(
                "USP_ALMACEN_SELALLACTIVEBYLOCAL"
                , ref parm
                );
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public AlmacenData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Inventario);
        }
        public void Dispose() => access.Dispose();
    }
}