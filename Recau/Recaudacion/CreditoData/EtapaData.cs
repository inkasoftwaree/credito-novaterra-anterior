using Microsoft.Data.SqlClient;
using Mozo.Comun.Data;
using Mozo.Comun.Helper.Enu;
using Mozo.Model.Urbano;
using System.Data;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	14/11/2022	Created
///</history>
namespace Mozo.UrbanoData;
public class EtapaData : SqlBaseData
{

    public SqlDataReader GetAllActive(SqlConnection cn, EtapaModel c)
    {
        SqlParameter[] pr = new SqlParameter[2];
        pr[0] = new SqlParameter("CoEmpresa", SqlDbType.Int);
        pr[0].Value = EnuCommon.EMPRESA_DEFAULT;
        pr[1] = new SqlParameter("CoProyecto", SqlDbType.Int);
        pr[1].Value = c.CoProyecto;
        return SqlHelper.ObtenerDR(cn, "Urbano.USP_ETAPA_SELALLACTIVE", pr);
    }

}