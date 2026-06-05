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
public class LoteData : SqlBaseData
{
    public LoteData() : base("Urbano") { }
    public SqlDataReader GetAllActiveByManzana(SqlConnection cn, LoteModel c)
    {
        SqlParameter[] pr = new SqlParameter[4];
        pr[0] = new SqlParameter("CoEmpresa", SqlDbType.Int);
        pr[0].Value = EnuCommon.EMPRESA_DEFAULT;
        pr[1] = new SqlParameter("CoProyecto", SqlDbType.Int);
        pr[1].Value = c.CoProyecto;
        pr[2] = new SqlParameter("CoEtapa", SqlDbType.Int);
        pr[2].Value = c.CoEtapa;
        pr[3] = new SqlParameter("NoManzana", SqlDbType.VarChar, 2);
        pr[3].Value = c.NoManzana;
        return SqlHelper.ObtenerDR(cn, "USP_LOTE_SELALLBYMANZANAACTIVE", pr);
    }

    public SqlDataReader GetAllActive(SqlConnection cn, LoteModel c)
    {
        SqlParameter[] pr = new SqlParameter[4];
        pr[0] = new SqlParameter("CoEmpresa", SqlDbType.Int);
        pr[0].Value = EnuCommon.EMPRESA_DEFAULT;
        pr[1] = new SqlParameter("CoProyecto", SqlDbType.Int);
        pr[1].Value = c.CoProyecto;
        pr[2] = new SqlParameter("CoEtapa", SqlDbType.Int);
        pr[2].Value = c.CoEtapa;
        pr[3] = new SqlParameter("NoManzana", SqlDbType.VarChar, 2);
        pr[3].Value = c.NoManzana;
        return SqlHelper.ObtenerDR(cn, "USP_LOTE_SELALLACTIVE", pr);
    }

}