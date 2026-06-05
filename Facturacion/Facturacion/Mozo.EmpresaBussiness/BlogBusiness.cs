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
    public class BlogBusiness : IDisposable
    {
        BlogData data;
        public int Insert(BlogModel c) => data.Insert(c);

        public int Update(BlogModel c) => data.Update(c);

        public int UpdateState(BlogModel c) => data.UpdateState(c);

        public int Delete(BlogModel c) => data.Delete(c);

        public IEnumerable<BlogModel> GetAll(BlogModel c) => data.GetAll(c);

        public BlogModel GetById(BlogModel c) => data.GetById(c);

        public int UpdateArchivo(BlogModel c) => data.UpdateArchivo(c);




        public BlogBusiness()
        {
            data = new BlogData();
        }
        public void Dispose() => data.Dispose();


    }
}