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
public class DocTipoPagoData : SqlBaseData
{
    public DocTipoPagoData() : base("Urbano") { }
    public int Insert(DocTipoPagoModel c)
    {
        SqlParameter[] pr = new SqlParameter[6];
        pr[0] = new SqlParameter("CoEmpresa", SqlDbType.Int);
        pr[0].Value = EnuCommon.EMPRESA_DEFAULT;
        pr[1] = new SqlParameter("CoDocTipoPago", SqlDbType.Int);
        pr[1].Value = c.CoDocTipoPago;
        pr[2] = new SqlParameter("CoDocPago", SqlDbType.Int);
        pr[2].Direction = ParameterDirection.InputOutput;
        pr[2].Value = c.CoDocPago;      
        pr[3] = new SqlParameter("CoTipoPago", SqlDbType.Int);
        pr[3].Value = c.CoTipoPago;
        pr[4] = new SqlParameter("NuTipoPago", SqlDbType.Int);
        pr[4].Value = c.NuTipoPago;
        pr[5] = new SqlParameter("CoUsuCre", SqlDbType.Int, 4);
        pr[5].Value = EnuCommon.USER_DEFAULT;
        SqlHelper.EjecutarQR("USP_DOCTIPOPAGO_INSERT", pr);
        return (int)pr[2].Value;
    }

    public void Update(DocTipoPagoModel c)
    {
        SqlParameter[] pr = new SqlParameter[6];
        pr[0] = new SqlParameter("CoEmpresa", SqlDbType.Int);
        pr[0].Value = EnuCommon.EMPRESA_DEFAULT;
        pr[1] = new SqlParameter("CoDocTipoPago", SqlDbType.Int);
        pr[1].Value = c.CoDocTipoPago;
        pr[2] = new SqlParameter("CoDocPago", SqlDbType.Int);
        pr[2].Direction = ParameterDirection.InputOutput;
        pr[2].Value = c.CoDocPago;
        pr[3] = new SqlParameter("CoTipoPago", SqlDbType.Int);
        pr[3].Value = c.CoTipoPago;
        pr[4] = new SqlParameter("NuTipoPago", SqlDbType.Int);
        pr[4].Value = c.NuTipoPago;


        pr[5] = new SqlParameter("CoUsuMod", SqlDbType.Int, 4);
        pr[5].Value = EnuCommon.USER_DEFAULT;
        SqlHelper.EjecutarQR("USP_DOCTIPOPAGO_UPDATE", pr);
    }



    public void Delete(DocTipoPagoModel c)
    {
        SqlParameter[] pr = new SqlParameter[3];
        pr[0] = new SqlParameter("CoEmpresa", SqlDbType.Int);
        pr[0].Value = EnuCommon.EMPRESA_DEFAULT;
        pr[1] = new SqlParameter("CoDocTipoPago", SqlDbType.Int);
        pr[1].Value = c.CoDocTipoPago;
        pr[2] = new SqlParameter("CoUsuEli", SqlDbType.Int, 4);
        pr[2].Value = EnuCommon.USER_DEFAULT;
        SqlHelper.EjecutarQR("USP_DOCTIPOPAGO_DELETEBYID", pr);
    }

    public SqlDataReader GetAll(SqlConnection cn, DocTipoPagoModel c)
    {
        SqlParameter[] pr = new SqlParameter[2];
        pr[0] = new SqlParameter("CoEmpresa", SqlDbType.Int);
        pr[0].Value = EnuCommon.EMPRESA_DEFAULT;
        pr[1] = new SqlParameter("CoDocPago", SqlDbType.Int);
        pr[1].Value = c.CoDocPago;
        return SqlHelper.ObtenerDR(cn, "USP_DOCTIPOPAGO_SELALL", pr);
    }

    public SqlDataReader GetById(SqlConnection cn, DocTipoPagoModel c)
    {
        SqlParameter[] pr = new SqlParameter[2];
        pr[0] = new SqlParameter("CoEmpresa", SqlDbType.Int);
        pr[0].Value = EnuCommon.EMPRESA_DEFAULT;
        pr[1] = new SqlParameter("CoDocTipoPago", SqlDbType.Int);
        pr[1].Value = c.CoDocTipoPago;
        return SqlHelper.ObtenerDR(cn, "USP_DOCTIPOPAGO_SELBYID", pr);
    }



}