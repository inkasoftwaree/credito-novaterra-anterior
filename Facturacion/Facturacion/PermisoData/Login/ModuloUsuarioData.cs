using Mozo.Comun.Data;
using Mozo.Comun.Helper.Enu;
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
    public class ModuloUsuarioData : IDisposable
    {
        BaseData access;
        public ModuloUsuarioModel GetById(ModuloUsuarioModel c)
        {
            Parameter[] parm =
            {
            new("@CoModuloUsuario", c.CoModuloUsuario)
        };

            var i = access.ExecuteReader<ModuloUsuarioModel>(
                "USP_MODULOUSUARIO_SELBYID"
                , ref parm
            ).FirstOrDefault();
            return i;
        }
        public ModuloUsuarioModel GetByModulo(ModuloUsuarioModel c)
        {
            Parameter[] parm =
            {
            new("@CoPersona", c.CoPersona),
            new("@CoModulo", c.CoModulo)
        };

            var i = access.ExecuteReader<ModuloUsuarioModel>(
                "USP_MODULOUSUARIO_SELBYMODULO"
                , ref parm
            ).FirstOrDefault();
            return i;
        }

        //public IEnumerable<ModuloUsuarioModel> _GetAllPersona(ModuloUsuarioModel c)
        //{
        //    Parameter[] parm = new Parameter[] {
        //         new Parameter("@CoEmpresa", c.CoEmpresa),
        //           new Parameter("@CoPersona", c.CoPersona),
        //        };
        //    try
        //    {
        //        IEnumerable<ModuloUsuarioModel> r = this.ExecuteReader<ModuloUsuarioModel>(
        //        "USP_MODULOUSUARIO_GETALLPERSONA"
        //        , ref parm
        //        );
        //        return r;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }

        //}

        public IEnumerable<ModuloUsuarioModel> GetAllPersona(ModuloUsuarioModel c)
        {
            Parameter[] parm =
            {
            new("@CoEmpresa", c.CoEmpresa),
            new("@CoPersona", c.CoPersona)
        };

            var r = access.ExecuteReader<ModuloUsuarioModel>(
                "USP_MODULOUSUARIO_SELALLPERSONA"
                , ref parm
            );
            return r;
        }


        public ModuloUsuarioData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Login);
        }
        public void Dispose() => access.Dispose();

    }
}