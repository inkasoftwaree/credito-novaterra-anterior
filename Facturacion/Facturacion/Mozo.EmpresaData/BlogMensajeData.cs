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
    public class BlogMensajeData : IDisposable
    {
        BaseData access;
        public int Insert(BlogMensajeModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoBlog", c.CoBlog ),
                new Parameter("@CoBlogMensaje", c.CoBlogMensaje ),
                new Parameter("@NoPersona", c.NoPersona ),
                new Parameter("@NoMensaje", c.NoMensaje ),
                new Parameter("@NoEmail", c.NoEmail ),
                new Parameter("@CoUsuCre", c.CoUsuarioLogin )
                };

            var result = access.ExecuteScalar<int>(
            "USP_BLOGMENSAJE_INSERT"
            , ref parm
            );
            return result;

        }

        public int Update(BlogMensajeModel c)
        {
            var parm = new Parameter[] {
            new Parameter("@CoEmpresa", c.CoEmpresa ),
            new Parameter("@CoBlog", c.CoBlog ),
            new Parameter("@CoBlogMensaje", c.CoBlogMensaje ),
            new Parameter("@NoPersona", c.NoPersona ),
            new Parameter("@NoMensaje", c.NoMensaje ),
            new Parameter("@NoEmail", c.NoEmail ),
            new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };


            var result = access.ExecuteScalar<int>(
            "USP_BLOGMENSAJE_UPDATE"
            , ref parm
            );
            return result;

        }

        public int Delete(BlogMensajeModel c)
        {
            var parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa ),
            new Parameter("@CoBlogMensaje", c.CoBlogMensaje ),
            new Parameter("@CoUsuEli", c.CoUsuarioLogin)
            };

            var result = access.ExecuteScalar<int>(
            "USP_BLOGMENSAJE_DELETEBYID"
            , ref parm
            );
            return result;

        }

        public IEnumerable<BlogMensajeModel> GetAll(BlogMensajeModel c)
        {
            var parm = new Parameter[] {
                  new Parameter("@CoEmpresa", c.CoEmpresa ),
                  new Parameter("@CoBlog", c.CoBlog )
            };

            var result = access.ExecuteReader<BlogMensajeModel>(
            "USP_BLOGMENSAJE_SELALL"
            , ref parm
            );
            return result;

        }

        public BlogMensajeModel GetById(BlogMensajeModel c)
        {
            var parm = new Parameter[] {
                  new Parameter("@CoEmpresa", c.CoEmpresa ),
                    new Parameter("@CoBlogMensaje", c.CoBlogMensaje),
            };

            var result = access.ExecuteReader<BlogMensajeModel>(
            "USP_BLOGMENSAJE_SELBYID"
            , ref parm
            ).FirstOrDefault();
            return result;

        }
        public BlogMensajeData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Empresa);
        }
        public void Dispose() => access.Dispose();
    }
}