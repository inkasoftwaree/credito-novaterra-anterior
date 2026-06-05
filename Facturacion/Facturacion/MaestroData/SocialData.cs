using Mozo.Comun.Data;
using Mozo.Comun.Helper.Enu;
using Mozo.Model;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	14/11/2022	Created
///</history>
namespace Mozo.MaestroData
{
    public class SocialData : IDisposable
    {
        BaseData access;

        public int Insert(SocialModel c)
        {
            var parm = new Parameter[] {
            new Parameter("@CoSocial", c.CoSocial ),
            new Parameter("@CoEmpresa", c.CoEmpresa ),
            new Parameter("@CoPersona", c.CoPersona ),
            new Parameter("@CoOrigen", c.CoOrigen ),
            new Parameter("@CoTipo", c.CoTipo ),
            new Parameter("@NoUrl", c.NoUrl ),
            new Parameter("@CoUsuCre", c.CoUsuarioLogin )
            };
            var result = access.ExecuteScalar<int>(
            "USP_SOCIAL_INSERT"
            , ref parm
            );
            return result;
        }

        public int Update(SocialModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoSocial", c.CoSocial ),
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoPersona", c.CoPersona ),
                new Parameter("@CoOrigen", c.CoOrigen ),
                new Parameter("@CoTipo", c.CoTipo ),
                new Parameter("@NoUrl", c.NoUrl ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };
            var result = access.ExecuteScalar<int>(
            "USP_SOCIAL_UPDATE"
            , ref parm
            );
            return result;
        }

        public int Delete(SocialModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
new Parameter("@CoSocial", c.CoSocial ),
new Parameter("@CoUsuEli", c.CoUsuarioLogin)
};
            var result = access.ExecuteScalar<int>(
            "USP_SOCIAL_DELETEBYID"
            , ref parm
            );
            return result;
        }

        public IEnumerable<SocialModel> GetAll(SocialModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                  new Parameter("@CoOrigen", c.CoOrigen ),
                new Parameter("@CoPersona", c.CoPersona),
                };
            var result = access.ExecuteReader<SocialModel>(
            "USP_SOCIAL_SELALL"
            , ref parm
            );
            return result;
        }
        public IEnumerable<SocialModel> GetAllActivo(SocialModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoOrigen", c.CoOrigen ),
                new Parameter("@CoPersona", c.CoPersona),
            };
            var result = access.ExecuteReader<SocialModel>("USP_SOCIAL_SELALLACTIVO", ref parm);
            return result;
        }
        public SocialModel GetById(SocialModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
new Parameter("@CoSocial", c.CoSocial ),

};
            try
            {
                var result = access.ExecuteReader<SocialModel>(
                "USP_SOCIAL_SELBYID"
                , ref parm
                ).FirstOrDefault();
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public SocialData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Maestro);
        }
        public void Dispose() => access.Dispose();

    }
}