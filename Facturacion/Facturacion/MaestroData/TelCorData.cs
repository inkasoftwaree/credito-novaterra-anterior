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
    public class TelCorData : IDisposable
    {
        BaseData access;

        public int Insert(TelCorModel c)
        {
            Parameter[] parm =  {
                new ("@CoEmpresa", c.CoEmpresa),
                new ("@CoTelCor", c.CoTelCor),
                new ("@CoOrigen", c.CoOrigen),
                new ("@CoPersona", c.CoPersona ),
                new ("@CoClasificacion", c.CoClasificacion ),
                new ("@CoTipo", c.CoTipo ),
                new ("@NoTelCor", c.NoTelCor ),
                 new ("@FlWhatsapp", c.FlWhatsapp ),
                 new ("@FlTelegram", c.FlTelegram ),
                new ("@CoUsuCre", c.CoUsuarioLogin)
            };


            int result = access.ExecuteScalar<int>(
            "USP_TELCOR_INSERT"
            , ref parm
            );
            return result;
        }

        public int Update(TelCorModel c)
        {
            Parameter[] parm =  {
                new ("@CoEmpresa", c.CoEmpresa),
                new ("@CoTelCor", c.CoTelCor),
                new ("@CoPersona", c.CoPersona ),
                new ("@CoClasificacion", c.CoClasificacion ),
                new ("@CoTipo", c.CoTipo ),
                 new ("@NoTelCor", c.NoTelCor ),
                   new ("@FlWhatsapp", c.FlWhatsapp ),
                 new ("@FlTelegram", c.FlTelegram ),
                new ("@CoUsuMod", c.CoUsuarioLogin)
            };


            int result = access.ExecuteScalar<int>(
            "USP_TELCOR_UPDATE"
            , ref parm
            );
            return result;
        }

        public int Delete(TelCorModel c)
        {
            Parameter[] parm =  {
                new ("@CoEmpresa", c.CoEmpresa),
                new ("@CoTelCor", c.CoTelCor),
                new ("@CoUsuEli", c.CoUsuarioLogin)
            };

            int result = access.ExecuteScalar<int>(
                "USP_TELCOR_DELETEBYID"
                , ref parm
                );
            return result;
        }

        public IEnumerable<TelCorModel> GetAll(TelCorModel c)
        {
            Parameter[] parm =  {
                 new ("@CoEmpresa", c.CoEmpresa),
                 new ("@CoOrigen", c.CoOrigen),
                 new ("@CoPersona", c.CoPersona),
                 new ("@CoClasificacion", c.CoClasificacion)
                };

            IEnumerable<TelCorModel> r = access.ExecuteReader<TelCorModel>(
            "USP_TELCOR_SELALL"
            , ref parm
            );
            return r;
        }

        public IEnumerable<TelCorModel> GetAllActivo(TelCorModel c)
        {
            Parameter[] parm =  {
                 new ("@CoEmpresa", c.CoEmpresa),
                 new ("@CoOrigen", c.CoOrigen),
                   new ("@CoClasificacion", c.CoClasificacion),
                 new ("@CoPersona", c.CoPersona)
                };

            IEnumerable<TelCorModel> r = access.ExecuteReader<TelCorModel>(
            "USP_TELCOR_SELALLACTIVO"
            , ref parm
            );
            return r;
        }
        public TelCorModel GetById(TelCorModel c)
        {
            Parameter[] parm =  {
                 new ("@CoEmpresa", c.CoEmpresa),
                 new ("@CoTelCor", c.CoTelCor)
                };

            TelCorModel i = access.ExecuteReader<TelCorModel>(
            "USP_TELCOR_SELBYID"
            , ref parm
            ).FirstOrDefault();
            return i;
        }

        public TelCorData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Maestro);
        }
        public void Dispose() => access.Dispose();
    }
}