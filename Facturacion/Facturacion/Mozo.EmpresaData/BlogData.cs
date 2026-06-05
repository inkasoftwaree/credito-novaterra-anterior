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
    public class BlogData : IDisposable
    {
        BaseData access;
        public int Insert(BlogModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoBlog", c.CoBlog),
                new Parameter("@CoServicio", c.CoServicio),
                new Parameter("@CoSubServicio", c.CoSubServicio),
                new Parameter("@NoTitulo", c.NoTitulo),
                new Parameter("@TxBlog", c.TxBlog),
                 new Parameter("@NoIdeaCentral", c.NoIdeaCentral),
                new Parameter("@FeBlog", c.FeBlog),
                 new Parameter("@CoAutor", c.CoAutor),
                new Parameter("@CoUsuCre", c.CoUsuarioLogin)
            };

            var result = access.ExecuteScalar<int>(
            "USP_BLOG_INSERT"
            , ref parm
            );
            return result;

        }

        public int Update(BlogModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoBlog", c.CoBlog),
                new Parameter("@CoServicio", c.CoServicio),
                new Parameter("@CoSubServicio", c.CoSubServicio),
                new Parameter("@NoTitulo", c.NoTitulo),
                new Parameter("@TxBlog", c.TxBlog),
                new Parameter("@NoIdeaCentral", c.NoIdeaCentral),
                new Parameter("@FeBlog", c.FeBlog),
                new Parameter("@CoAutor", c.CoAutor),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin)
            };

            var result = access.ExecuteScalar<int>(
            "USP_BLOG_UPDATE"
            , ref parm
            );
            return result;

        }

        public int UpdateState(BlogModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoBlog", c.CoBlog),
                new Parameter("@CoEstReg", c.CoEstReg),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin)
            };

            var result = access.ExecuteScalar<int>(
            "USP_BLOG_UPDATESTATE"
            , ref parm
            );
            return result;

        }

        public int Delete(BlogModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoBlog", c.CoBlog ),
                new Parameter("@CoUsuEli", c.CoUsuarioLogin)
            };

            var result = access.ExecuteScalar<int>(
            "USP_BLOG_DELETEBYID"
            , ref parm
            );
            return result;

        }

        public IEnumerable<BlogModel> GetAll(BlogModel c)
        {
            var parm = new Parameter[] {
                   new Parameter("@PageSize", c.PageSize),
                new Parameter("@PageIndex", c.PageIndex),
                new Parameter("@CoEmpresa", c.CoEmpresa)
            };

            var result = access.ExecuteReader<BlogModel>(
            "USP_BLOG_SELALL"
            , ref parm
            );
            return result;

        }

        public BlogModel GetById(BlogModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoBlog", c.CoBlog )
            };

            var result = access.ExecuteReader<BlogModel>(
            "USP_BLOG_SELBYID"
            , ref parm
            ).FirstOrDefault();
            return result;

        }


        //        @CoEmpresa  INT,
        //@CoBlog  Int,
        //@NoArchivo varchar(250),
        //@NoExtension varchar(5),
        //@CoUsuMod INT) AS
        public int UpdateArchivo(BlogModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoBlog", c.CoBlog),
                new Parameter("@NoArchivo", c.NoArchivo),
                 new Parameter("@NoExtension", c.NoExtension),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin)
            };

            int result = access.ExecuteScalar<int>(
            "USP_BLOG_UPDATEARCHIVO"
            , ref parm
            );
            return result;

        }




        public BlogData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Empresa);
        }
        public void Dispose() => access.Dispose();


    }
}