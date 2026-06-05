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
    public class ArticuloImagenData : IDisposable
    {
        BaseData access;
        public int Insert(ArticuloImagenModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoArticulo", c.CoArticulo ),
                new Parameter("@CoArticuloImagen", c.CoArticuloImagen ),
                new Parameter("@CoTipoArticuloImagen", c.CoTipoArticuloImagen ),
                new Parameter("@NuOrden", c.NuOrden ),
                new Parameter("@TxDescripcion", c.TxDescripcion ),
                 new Parameter("@NoUrl", c.NoUrl ),
                new Parameter("@CoUsuCre", c.CoUsuarioLogin )
            };
            var result = access.ExecuteScalar<int>(
            "USP_ARTICULOIMAGEN_INSERT"
            , ref parm
            );
            return result;
        }

        public int Update(ArticuloImagenModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoArticulo", c.CoArticulo ),
                new Parameter("@CoArticuloImagen", c.CoArticuloImagen ),
                new Parameter("@CoTipoArticuloImagen", c.CoTipoArticuloImagen ),
                new Parameter("@NuOrden", c.NuOrden ),
                new Parameter("@TxDescripcion", c.TxDescripcion ),
                new Parameter("@NoUrl", c.NoUrl ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };
            var result = access.ExecuteScalar<int>(
            "USP_ARTICULOIMAGEN_UPDATE"
            , ref parm
            );
            return result;
        }

        public int Delete(ArticuloImagenModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoArticuloImagen", c.CoArticuloImagen ),
                new Parameter("@CoUsuEli", c.CoUsuarioLogin)
            };
            var result = access.ExecuteScalar<int>(
            "USP_ARTICULOIMAGEN_DELETEBYID"
            , ref parm
            );
            return result;
        }

        public IEnumerable<ArticuloImagenModel> GetAll(ArticuloImagenModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoArticulo", c.CoArticulo )
            };
            var result = access.ExecuteReader<ArticuloImagenModel>(
            "USP_ARTICULOIMAGEN_SELALL"
            , ref parm
            );
            return result;
        }

        public ArticuloImagenModel GetById(ArticuloImagenModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoArticuloImagen", c.CoArticuloImagen ),
            };
            try
            {
                var result = access.ExecuteReader<ArticuloImagenModel>(
                "USP_ARTICULOIMAGEN_SELBYID"
                , ref parm
                ).FirstOrDefault();
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public int UpdateState(ArticuloImagenModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoArticuloImagen", c.CoArticuloImagen),
                new Parameter("@CoEstReg", c.CoEstReg),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin)
            };

            var result = access.ExecuteScalar<int>(
            "USP_ARTICULOIMAGEN_UPDATESTATE"
            , ref parm
            );
            return result;

        }

        public IEnumerable<ArticuloImagenModel> GetAllActive(ArticuloImagenModel c)
        {
            Parameter[] parm = new[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa ),
                 new Parameter("@CoArticulo", c.CoArticulo),
            };
            try
            {
                var result = access.ExecuteReader<ArticuloImagenModel>(
                "USP_ARTICULOIMAGEN_SELALLACTIVE"
                , ref parm
                );
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int UpdateArchivo(ArticuloImagenModel c)
        {
            Parameter[] parm =  {
                new ("@CoEmpresa", c.CoEmpresa),
                new ("@CoArticuloImagen", c.CoArticuloImagen),
                new ("@NoArchivo", c.NoArchivo ),
                new ("@NoExtension", c.NoExtension),
                new ("@CoUsuMod", c.CoUsuarioLogin)
            };

            int result = access.ExecuteScalar<int>(
            "USP_ARTICULOIMAGEN_UPDATEARCHIVO"
            , ref parm
            );
            return result;

        }

        public ArticuloImagenData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Inventario);
        }
        public void Dispose() => access.Dispose();

    }
}