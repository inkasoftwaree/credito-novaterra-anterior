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
    public class SignUpData : IDisposable
    {
        BaseData access;

        public PermisoModel Insert(PersonaModel Persona)
        {
            Parameter[] parm =
            {
            new("@CoEmpresa", Persona.CoEmpresa),
            new("@CoModulo", Persona.CoModulo),
            //new("@CoPerfil", Persona.Permiso.CoPerfil),
            new("@NoEmpresa", Persona.NoEmpresa),
            new("@NoEmpresaCorto", Persona.NoEmpresaCorto),
            new("@NoCorreoElectronico", Persona.NoCorreoElectronico),
            new("@NoTelefonoMovil", Persona.NoTelefonoMovil),
            new("@NoClave", Persona.Permiso.NoClave),
            new("@FeExpiracion", Persona.Permiso.FeExpiracion),
            new("@NoPersona", Persona.NoPersona),
            new("@NoApellidoP", Persona.NoApellidoP),
            new("@CoUsuCre", Persona.CoUsuarioLogin)
        };

            var result = access.ExecuteReader<PermisoModel>(
             "Usp_SignUp_Insert"
                , ref parm
            ).FirstOrDefault();
            return result;
            //return int.Parse(parm[0].Value.ToString());
        }
        public PermisoModel AddApp(PersonaModel Persona)
        {
            Parameter[] parm =
            {
            new("@CoEmpresa", Persona.CoEmpresa),
            new("@CoPersona", Persona.CoPersona),
            new("@CoModuloPadre", Persona.CoModulo),
            new("@FeExpiracion", Persona.Permiso.FeExpiracion),
            new("@CoUsuCre", Persona.CoUsuarioLogin)
        };

            PermisoModel result = access.ExecuteReader<PermisoModel>(
             "Usp_SignUp_AddApp"
                , ref parm
            ).FirstOrDefault();
            return result;
            //return int.Parse(parm[0].Value.ToString());
        }

        public SignUpData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Login);
        }
        public void Dispose() => access.Dispose();


    }

}