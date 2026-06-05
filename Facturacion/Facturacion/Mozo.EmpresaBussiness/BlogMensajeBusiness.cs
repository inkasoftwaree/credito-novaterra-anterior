using Mozo.EmpresaData;
using Mozo.Model.Empresa;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	14/11/2022	Created
///</history>
namespace Mozo.EmpresaBusiness
{
    public class BlogMensajeBusiness : IDisposable
    {
        BlogMensajeData data;
        public int Insert(BlogMensajeModel c) => data.Insert(c);
        public int Update(BlogMensajeModel c) => data.Update(c);
        public int Delete(BlogMensajeModel c) => data.Delete(c);
        public IEnumerable<BlogMensajeModel> GetAll(BlogMensajeModel c) => data.GetAll(c);
        public BlogMensajeModel GetById(BlogMensajeModel c) => data.GetById(c);
        public BlogMensajeBusiness()
        {
            data = new BlogMensajeData();
        }
        public void Dispose() => data.Dispose();
    }
}