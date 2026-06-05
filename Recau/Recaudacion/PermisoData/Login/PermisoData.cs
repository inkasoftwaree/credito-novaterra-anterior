using Microsoft.Data.SqlClient;
using Mozo.Comun.Data;
using Mozo.Comun.Helper.Enu;
using Mozo.Model.Seguridad;
using System.Data;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	14/11/2022	Created
///</history>
namespace Mozo.SeguridadData.Login
{
    public class PermisoData : SqlBaseData
    {

        public SqlDataReader GetByUser(SqlConnection cn, PermisoModel c)
        {
            SqlParameter[] pr = new SqlParameter[4];
            pr[0] = new SqlParameter("CoEmpresa", SqlDbType.Int);
            pr[0].Value = EnuCommon.EMPRESA_DEFAULT;
            pr[1] = new SqlParameter("NuDocumento", SqlDbType.VarChar);
            pr[1].Value = c.NuDocumento;
            pr[2] = new SqlParameter("NoUsuario", SqlDbType.VarChar);
            pr[2].Value = c.NoUsuario;
            pr[3] = new SqlParameter("NoClave", SqlDbType.VarChar);
            pr[3].Value = c.NoClave;
            return SqlHelper.ObtenerDR(cn, "Login.USP_PERMISO_SELBYUSER", pr);
        }

    }
}