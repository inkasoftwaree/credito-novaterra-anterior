using Microsoft.Data.SqlClient;
using Mozo.Comun.Data;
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
public class TipoGeneralData : SqlBaseData
{

    public SqlDataReader GetAllActive(SqlConnection cn, TipoGeneralModel c)
    {
        SqlParameter[] pr = new SqlParameter[1];
        pr[0] = new SqlParameter("CoGrupo", SqlDbType.Int);
        pr[0].Value = c.CoGrupo;
        return SqlHelper.ObtenerDR(cn, "Maestros.USP_TIPOGENERAL_SELALLACTIVO", pr);
    }

}