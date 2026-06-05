using Mozo.Comun.Data;
using Mozo.Comun.Helper.Enu;
using Mozo.Model.Maestro;
using Mozo.Model.Seguridad;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	16/11/2018	Created
///</history>
namespace Mozo.SeguridadData.Login
{

    public class PermisoData : IDisposable
    {
        BaseData access;

        public PersonaModel GetByUser(PermisoModel c)
        {
            Parameter[] parm =
            {
           new("@CoEmpresa", c.CoEmpresa),
           new("@NuDocumento", c.NuDocumento),
           new("@NoUsuario", c.NoUsuario),
           new("@NoClave", c.NoClave)
        };

            var i = access.ExecuteReader<PersonaModel>(
                "USP_PERMISO_SELBYUSER"
                , ref parm
            ).FirstOrDefault();
            return i;
        }
        public PersonaModel GetById(PermisoModel c)
        {
            Parameter[] parm =
            {
           new("@CoEmpresa", c.CoEmpresa),
           new("@CoPermiso", c.CoPermiso),
        };

            var i = access.ExecuteReader<PersonaModel>(
                "USP_PERMISO_SELBYID"
                , ref parm
            ).FirstOrDefault();
            return i;
        }
        public PersonaModel GetByCuenta(PermisoModel c)
        {

            //USP_PERMISO_SELBYUSER
            Parameter[] parm =
            {
           new("@NoUsuario", c.NoUsuario)
        };

            var i = access.ExecuteReader<PersonaModel>(
                "Usp_Permiso_GetByCuenta"
                , ref parm
            ).FirstOrDefault();
            return i;
        }

        public int UpdateLanguage(PermisoModel c)
        {
            Parameter[] parm =
            {
            new("@CoEmpresa", c.CoEmpresa),
            new("@CoPermiso", c.CoPermiso),
            new("@CoLang", c.CoLang)
        };

            var result = access.ExecuteScalar<int>(
                "USP_PERMISO_UPDATELANGUAGE"
                , ref parm
            );
            return result;
        }

        public PermisoData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Login);
        }
        public void Dispose() => access.Dispose();


    }
}
