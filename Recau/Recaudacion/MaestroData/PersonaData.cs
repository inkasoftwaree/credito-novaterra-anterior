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
public class PersonaData : SqlBaseData
{

    public SqlDataReader GetAllActive(SqlConnection cn, PersonaModel c)
    {
        SqlParameter[] pr = new SqlParameter[4];
        pr[0] = new SqlParameter("CoEmpresa", SqlDbType.Int);
        pr[0].Value = EnuCommon.EMPRESA_DEFAULT;
        pr[1] = new SqlParameter("CoModulo", SqlDbType.Int);
        pr[1].Value = c.CoModulo;
        pr[2] = new SqlParameter("CoTipoPersona", SqlDbType.Int);
        pr[2].Value = c.CoTipoPersona;
        pr[3] = new SqlParameter("NoInputSearch", SqlDbType.VarChar, 150);
        pr[3].Value = c.NoInputSearch;
        return SqlHelper.ObtenerDR(cn, "Maestros.USP_PERSONA_SELALLACTIVO", pr);
    }

}