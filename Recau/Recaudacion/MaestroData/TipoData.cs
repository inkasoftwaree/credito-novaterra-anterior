using Microsoft.Data.SqlClient;
using Mozo.Comun.Data;
using Mozo.Comun.Helper.Enu;
using Mozo.Model.Maestro;
using System.Data;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	14/11/2022	Created
///</history>
namespace Mozo.MaestroData;
public class TipoData : SqlBaseData
{

    public SqlDataReader GetAllActive(SqlConnection cn, TipoModel c)
    {
        SqlParameter[] pr = new SqlParameter[3];
        pr[0] = new SqlParameter("CoEmpresa", SqlDbType.Int);
        pr[0].Value = EnuCommon.EMPRESA_DEFAULT;
        pr[1] = new SqlParameter("CoGrupo", SqlDbType.Int);
        pr[1].Value = c.CoGrupo;
        pr[2] = new SqlParameter("NoInputSearch", SqlDbType.VarChar, 150);
        pr[2].Value = c.NoInputSearch;
        return SqlHelper.ObtenerDR(cn, "Maestros.USP_TIPO_SELALLACTIVO", pr);
    }

}