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
    public class ImagenWebBusiness : IDisposable
    {
        ImagenWebData data;
        public int Insert(ImagenWebModel c) => data.Insert(c);

        public int Update(ImagenWebModel c) => data.Update(c);
        public int Delete(ImagenWebModel c) => data.Delete(c);
        public IEnumerable<ImagenWebModel> GetAll(ImagenWebModel c) => data.GetAll(c);
        public ImagenWebModel GetById(ImagenWebModel c) => data.GetById(c);
        public int UpdateArchivo(ImagenWebModel c) => data.UpdateArchivo(c);
        public int UpdateState(ImagenWebModel c) => data.UpdateState(c);

        public ImagenWebBusiness()
        {
            data = new ImagenWebData();
        }
        public void Dispose() => data.Dispose();
    }
}