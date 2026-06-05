using Mozo.MaestroData;
using Mozo.Model;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	06/10/2022	Created
///</history>
namespace Mozo.MaestroBusiness
{
    public class SocialBusiness : IDisposable
    {
        SocialData data;
        public SocialBusiness()
        {
            data = new SocialData();
        }
        public void Dispose() => data.Dispose();

        public IEnumerable<SocialModel> GetAll(SocialModel c) => data.GetAll(c);
        public IEnumerable<SocialModel> GetAllActivo(SocialModel c) => data.GetAllActivo(c);
        public SocialModel GetById(SocialModel c) => data.GetById(c);
        public int Insert(SocialModel c) => data.Insert(c);
        public int Delete(SocialModel c) => data.Delete(c);
        public int Update(SocialModel c) => data.Update(c);

    }
}