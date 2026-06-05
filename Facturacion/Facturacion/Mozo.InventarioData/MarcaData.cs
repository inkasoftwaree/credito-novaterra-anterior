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
    public class MarcaData : IDisposable
    {
        BaseData access;
        public int Insert(MarcaModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoMarca", c.CoMarca ),
                new Parameter("@NuOrden", c.NuOrden ),
                new Parameter("@NoMarca", c.NoMarca ),
                new Parameter("@TxDescripcion", c.TxDescripcion ),
                new Parameter("@CoUsuCre", c.CoUsuarioLogin )
                };
            var result = access.ExecuteScalar<int>(
            "USP_MARCA_INSERT"
            , ref parm
            );
            return result;
        }

        public int Update(MarcaModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoMarca", c.CoMarca ),
                new Parameter("@NuOrden", c.NuOrden ),
                new Parameter("@NoMarca", c.NoMarca ),
                new Parameter("@TxDescripcion", c.TxDescripcion ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };
            var result = access.ExecuteScalar<int>(
            "USP_MARCA_UPDATE"
            , ref parm
            );
            return result;
        }

        public int Delete(MarcaModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoMarca", c.CoMarca ),
                new Parameter("@CoUsuEli", c.CoUsuarioLogin)
            };
            var result = access.ExecuteScalar<int>(
            "USP_MARCA_DELETEBYID"
            , ref parm
            );
            return result;
        }

        public IEnumerable<MarcaModel> GetAll(MarcaModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@NoInputSearch", c.NoInputSearch ),
                new Parameter("@PageSize", c.PageSize),
                new Parameter("@PageIndex", c.PageIndex)
            };
            var result = access.ExecuteReader<MarcaModel>(
            "USP_MARCA_SELALL"
            , ref parm
            );
            return result;
        }

        public MarcaModel? GetById(MarcaModel? c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoMarca", c.CoMarca )
            };
            try
            {
                var result = access.ExecuteReader<MarcaModel>(
                "USP_MARCA_SELBYID"
                , ref parm
                ).FirstOrDefault();
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public int UpdateState(MarcaModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoMarca", c.CoMarca ),
                new Parameter("@CoEstReg", c.CoEstReg ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin)
            };
            try
            {
                var result = access.ExecuteScalar<int>(
                "USP_MARCA_UPDATESTATE"
                , ref parm
                );
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public IEnumerable<MarcaModel> GetAllActive(MarcaModel c)
        {
            Parameter[] parm = new[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa ),
                  new Parameter("@NoMarca", c.NoMarca )
            };
            try
            {
                var result = access.ExecuteReader<MarcaModel>(
                "USP_MARCA_SELALLACTIVE"
                , ref parm
                );
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public MarcaModel? GetOrdenNext(MarcaModel? c)
        {
            Parameter[] parm = new[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa )
            };
            try
            {
                var result = access.ExecuteReader<MarcaModel>(
                "USP_MARCA_SELORDENNEXT"
                , ref parm
                ).FirstOrDefault();
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int UpdateArchivo(MarcaModel c)
        {
            Parameter[] parm =  {
                new ("@CoEmpresa", c.CoEmpresa),
                new ("@CoMarca", c.CoMarca),
                new ("@NoArchivo", c.NoArchivo ),
                new ("@NoExtension", c.NoExtension),
                new ("@CoUsuMod", c.CoUsuarioLogin)
            };

            int result = access.ExecuteScalar<int>(
            "USP_MARCA_UPDATEARCHIVO"
            , ref parm
            );
            return result;
        }
        public MarcaData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Inventario);
        }
        public void Dispose() => access.Dispose();
    }
}