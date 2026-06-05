using Mozo.MaestroData;
using Mozo.Model;
namespace Mozo.MaestroBusiness
{
    public class UbigeoBusiness : IDisposable
    {
        UbigeoData data;
        public UbigeoBusiness()
        {
            data = new UbigeoData();
        }
        public void Dispose() => data.Dispose();
        public UbigeoModel GetById(UbigeoModel c) => data.GetById(c);
        public IEnumerable<UbigeoModel> GetAllDepartamento(UbigeoModel c) => data.GetAllDepartamento(c);
        public IEnumerable<UbigeoModel> GetAllProvincia(UbigeoModel c) => data.GetAllProvincia(c);
        public IEnumerable<UbigeoModel> GetAllDistrito(UbigeoModel c) => data.GetAllDistrito(c);


    }
}