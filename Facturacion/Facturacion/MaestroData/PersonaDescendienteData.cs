using Mozo.Comun.Data;
using Mozo.Comun.Helper.Enu;
using Mozo.Model.Maestro;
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
    public class PersonaDescendienteData : IDisposable
    {
        BaseData access;

        public int Insert(PersonaDescendienteModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoPersonaDescendiente", c.CoPersonaDescendiente ),
                new Parameter("@CoTipoDescendiente", c.CoTipoDescendiente ),
                new Parameter("@CoPersonaPadre", c.CoPersonaPadre ),
                new Parameter("@CoPersonaHijo", c.CoPersonaHijo ),
                new Parameter("@CoUsuCre", c.CoUsuarioLogin )
                };
            var result = access.ExecuteScalar<int>(
            "USP_PERSONADESCENDIENTE_INSERT"
            , ref parm
            );
            return result;
        }

        public int Update(PersonaDescendienteModel c)
        {
            var parm = new Parameter[] {
            new Parameter("@CoEmpresa", c.CoEmpresa ),
            new Parameter("@CoPersonaDescendiente", c.CoPersonaDescendiente ),
            new Parameter("@CoTipoDescendiente", c.CoTipoDescendiente ),
            new Parameter("@CoPersonaPadre", c.CoPersonaPadre ),
            new Parameter("@CoPersonaHijo", c.CoPersonaHijo ),
            new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };
            var result = access.ExecuteScalar<int>(
            "USP_PERSONADESCENDIENTE_UPDATE"
            , ref parm
            );
            return result;
        }

        public int Delete(PersonaDescendienteModel c)
        {
            var parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoPersonaDescendiente", c.CoPersonaDescendiente ),
                new Parameter("@CoUsuEli", c.CoUsuarioLogin)
            };
            var result = access.ExecuteScalar<int>(
            "USP_PERSONADESCENDIENTE_DELETEBYID"
            , ref parm
            );
            return result;
        }

        public IEnumerable<PersonaDescendienteModel> GetAll(PersonaDescendienteModel c)
        {
            var parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa ),
                  new Parameter("@CoPersonaPadre", c.CoPersonaPadre )
                };
            var result = access.ExecuteReader<PersonaDescendienteModel>(
            "USP_PERSONADESCENDIENTE_SELALL"
            , ref parm
            );
            return result;
        }

        public PersonaDescendienteModel GetById(PersonaDescendienteModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoPersonaDescendiente", c.CoPersonaDescendiente )
            };
            try
            {
                var result = access.ExecuteReader<PersonaDescendienteModel>(
                "USP_PERSONADESCENDIENTE_SELBYID"
                , ref parm
                ).FirstOrDefault();
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public PersonaDescendienteData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Maestro);
        }
        public void Dispose() => access.Dispose();

    }
}