using Mozo.Comun.Data;
using Mozo.Comun.Helper.Enu;
using Mozo.Model.Empresa;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	14/11/2022	Created
///</history>
namespace Mozo.EmpresaData
{
    public class ImagenWebData : IDisposable
    {
        BaseData access;
        public int Insert(ImagenWebModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoImagenWeb", c.CoImagenWeb),
                new Parameter("@NoImagenWeb", c.NoImagenWeb),
                new Parameter("@TxDescripcion", c.TxDescripcion),
                new Parameter("@NuAncho", c.NuAncho ),
                new Parameter("@NuLargo", c.NuLargo ),
                new Parameter("@CoUsuCre", c.CoUsuarioLogin )
            };
            var result = access.ExecuteScalar<int>(
            "USP_IMAGENWEB_INSERT"
            , ref parm
            );
            return result;
        }

        public int Update(ImagenWebModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoImagenWeb", c.CoImagenWeb ),
                new Parameter("@NoImagenWeb", c.NoImagenWeb),
                new Parameter("@TxDescripcion", c.TxDescripcion),
                new Parameter("@NuAncho", c.NuAncho ),
                new Parameter("@NuLargo", c.NuLargo ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };
            var result = access.ExecuteScalar<int>(
            "USP_IMAGENWEB_UPDATE"
            , ref parm
            );
            return result;
        }

        public int Delete(ImagenWebModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoImagenWeb", c.CoImagenWeb ),
                new Parameter("@CoUsuEli", c.CoUsuarioLogin)
            };
            var result = access.ExecuteScalar<int>(
            "USP_IMAGENWEB_DELETEBYID"
            , ref parm
            );
            return result;
        }

        public IEnumerable<ImagenWebModel> GetAll(ImagenWebModel c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa )
            };
            var result = access.ExecuteReader<ImagenWebModel>(
            "USP_IMAGENWEB_SELALL"
            , ref parm
            );
            return result;
        }

        public ImagenWebModel GetById(ImagenWebModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoImagenWeb", c.CoImagenWeb )
            };
            try
            {
                var result = access.ExecuteReader<ImagenWebModel>(
                "USP_IMAGENWEB_SELBYID"
                , ref parm
                ).FirstOrDefault();
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }



        public int UpdateArchivo(ImagenWebModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoImagenWeb", c.CoImagenWeb),
                new Parameter("@NoArchivo", c.NoArchivo ),
                new Parameter("@NoExtension", c.NoExtension),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin)
            };

            int result = access.ExecuteScalar<int>(
            "USP_IMAGENWEB_UPDATEARCHIVO"
            , ref parm
            );
            return result;

        }
        public int UpdateState(ImagenWebModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoImagenWeb", c.CoImagenWeb ),
                new Parameter("@CoEstReg", c.CoEstReg ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin)
                };

            var result = access.ExecuteScalar<int>(
            "USP_IMAGENWEB_UPDATESTATE"
            , ref parm
            );
            return result;

        }

        public ImagenWebData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Empresa);
        }
        public void Dispose() => access.Dispose();
    }
}