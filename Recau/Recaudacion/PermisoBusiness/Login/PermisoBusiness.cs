using Microsoft.Data.SqlClient;
using Mozo.Comun.Data;
using Mozo.Comun.Helper.Global;
using Mozo.Model.Maestro;
using Mozo.Model.Seguridad;
using Mozo.SeguridadData.Login;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	14/11/2022	Created
///</history>
namespace Mozo.SeguridadBusiness.Login
{
    public class PermisoBusiness : SqlBaseBussines
    {
        PermisoData data;
        public PersonaModel GetByUser(PermisoModel c)
        {
            PersonaModel? i = null;
            SqlConnection cn = new SqlConnection(RecaudacionSchema);
            SqlDataReader? dr = null;
            try
            {
                dr = data.GetByUser(cn, c);
                if (dr.Read())
                {
                    i = new PersonaModel();
                    i.CoEmpresa = dr.Num("CoEmpresa");
                    i.CoPersona = dr.Num("CoPersona");
                    i.NoPersona = dr.Text("NoPersona");
                    i.NoApellidoP = dr.Text("NoApellidoP");
                    i.NoApellidoM = dr.Text("NoApellidoM");
                    i.NoArchivo = dr.Text("NoArchivo");
                    i.NoExtension = dr.Text("NoExtension");

                    i.Permiso = new();
                    i.Permiso.CoPermiso = dr.Num("Permiso.CoPermiso");
                    i.Permiso.NoUsuario = dr.Text("Permiso.NoUsuario");
                    i.Permiso.CoLang = dr.Text("Permiso.CoLang");

                }
                return i;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                pCloseDR(cn, dr);
            }
        }

        public PermisoBusiness()
        {
            data = new PermisoData();
        }

        //Destruir Objetos
        bool disposed = false;
        protected override void Dispose(bool disposing)
        {
            if (disposed) return;
            if (disposing)
            {
                data = new PermisoData();
            }
            disposed = true;
            base.Dispose(disposing);
        }

        ~PermisoBusiness() { Dispose(false); }
    }
}