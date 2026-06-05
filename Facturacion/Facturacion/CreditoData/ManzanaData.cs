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
public class ManzanaData : SqlBaseData
{
    public ManzanaData() : base("Urbano") { }
    public SqlDataReader GetAllActive(SqlConnection cn, ManzanaModel c)
    {
        SqlParameter[] pr = new SqlParameter[2];
        pr[0] = new SqlParameter("CoEmpresa", SqlDbType.Int);
        pr[0].Value = EnuCommon.EMPRESA_DEFAULT;
        pr[1] = new SqlParameter("CoEtapa", SqlDbType.Int);
        pr[1].Value = c.CoEtapa;
        return SqlHelper.ObtenerDR(cn, "USP_MANZANA_SELACTIVEALL", pr);
    }

}