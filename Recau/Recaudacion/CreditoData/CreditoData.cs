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
public class CreditoData : SqlBaseData
{
    public int Insert(CreditoModel c)
    {
        SqlParameter[] pr = new SqlParameter[12];
        pr[0] = new SqlParameter("CoEmpresa", SqlDbType.Int);
        pr[0].Value = EnuCommon.EMPRESA_DEFAULT;
        pr[1] = new SqlParameter("CoProyecto", SqlDbType.Int);
        pr[1].Value = c.CoProyecto;
        pr[2] = new SqlParameter("CoCredito", SqlDbType.Int);
        pr[2].Direction = ParameterDirection.InputOutput;
        pr[2].Value = c.CoCredito;
        pr[3] = new SqlParameter("CoCliente", SqlDbType.Int);
        pr[3].Value = c.CoCliente;
        pr[4] = new SqlParameter("CoVendedor", SqlDbType.Int);
        pr[4].Value = c.CoVendedor;
        pr[5] = new SqlParameter("CoEtapa", SqlDbType.Int);
        pr[5].Value = c.CoEtapa;
        pr[6] = new SqlParameter("CoLote", SqlDbType.Int);
        pr[6].Value = c.CoLote;
        pr[7] = new SqlParameter("FeCredito", SqlDbType.VarChar, 8);
        pr[7].Value = c.FeCredito;
        pr[8] = new SqlParameter("CoModoPago", SqlDbType.Int);
        pr[8].Value = c.CoModoPago;
        pr[9] = new SqlParameter("SsMonto", SqlDbType.Decimal);
        pr[9].Value = c.SsMonto;

        pr[10] = new SqlParameter("CoEstReg", SqlDbType.Int);
        pr[10].Value = c.CoEstReg;

        pr[11] = new SqlParameter("CoUsuCre", SqlDbType.Int, 4);
        pr[11].Value = EnuCommon.USER_DEFAULT;
        SqlHelper.EjecutarQR("Urbano.USP_CREDITO_INSERT", pr);
        return (int)pr[2].Value;
    }

    public void Update(CreditoModel c)
    {
        SqlParameter[] pr = new SqlParameter[12];
        pr[0] = new SqlParameter("CoEmpresa", SqlDbType.Int);
        pr[0].Value = EnuCommon.EMPRESA_DEFAULT;
        pr[1] = new SqlParameter("CoProyecto", SqlDbType.Int);
        pr[1].Value = c.CoProyecto;
        pr[2] = new SqlParameter("CoCredito", SqlDbType.Int);
        pr[2].Direction = ParameterDirection.InputOutput;
        pr[2].Value = c.CoCredito;
        pr[3] = new SqlParameter("CoCliente", SqlDbType.Int);
        pr[3].Value = c.CoCliente;
        pr[4] = new SqlParameter("CoVendedor", SqlDbType.Int);
        pr[4].Value = c.CoVendedor;
        pr[5] = new SqlParameter("CoEtapa", SqlDbType.Int);
        pr[5].Value = c.CoEtapa;
        pr[6] = new SqlParameter("CoLote", SqlDbType.Int);
        pr[6].Value = c.CoLote;
        pr[7] = new SqlParameter("FeCredito", SqlDbType.VarChar, 8);
        pr[7].Value = c.FeCredito;
        pr[8] = new SqlParameter("CoModoPago", SqlDbType.Int);
        pr[8].Value = c.CoModoPago;
        pr[9] = new SqlParameter("SsMonto", SqlDbType.Decimal);
        pr[9].Value = c.SsMonto;

        pr[10] = new SqlParameter("CoEstReg", SqlDbType.Int);
        pr[10].Value = c.CoEstReg;

        pr[11] = new SqlParameter("CoUsuMod", SqlDbType.Int, 4);
        pr[11].Value = EnuCommon.USER_DEFAULT;
        SqlHelper.EjecutarQR("Urbano.USP_CREDITO_UPDATE", pr);
    }



    public void Delete(CreditoModel c)
    {
        SqlParameter[] pr = new SqlParameter[3];
        pr[0] = new SqlParameter("CoEmpresa", SqlDbType.Int);
        pr[0].Value = EnuCommon.EMPRESA_DEFAULT;
        pr[1] = new SqlParameter("CoCredito", SqlDbType.Int);
        pr[1].Value = c.CoCredito;

        pr[2] = new SqlParameter("CoUsuEli", SqlDbType.Int, 4);
        pr[2].Value = EnuCommon.USER_DEFAULT;
        SqlHelper.EjecutarQR("Urbano.USP_CREDITO_DELETE", pr);
    }

    public SqlDataReader GetAll(SqlConnection cn, CreditoModel c)
    {
        SqlParameter[] pr = new SqlParameter[9];
        pr[0] = new SqlParameter("CoEmpresa", SqlDbType.Int);
        pr[0].Value = EnuCommon.EMPRESA_DEFAULT;
        pr[1] = new SqlParameter("CoProyecto", SqlDbType.Int);
        pr[1].Value = c.CoProyecto;
        pr[2] = new SqlParameter("CoEtapa", SqlDbType.Int);
        pr[2].Value = c.CoEtapa;
        pr[3] = new SqlParameter("NoManzana", SqlDbType.VarChar, 2);
        pr[3].Value = c.NoManzana;
        pr[4] = new SqlParameter("CoLote", SqlDbType.Int);
        pr[4].Value = c.Lote.CoLote;
        pr[5] = new SqlParameter("NoInputSearch", SqlDbType.VarChar, 150);
        pr[5].Value = c.NoInputSearch;

        pr[6] = new SqlParameter("CoEstReg", SqlDbType.Int);
        pr[6].Value = c.CoEstReg;

        pr[7] = new SqlParameter("FeInicial", SqlDbType.VarChar, 8);
        pr[7].Value = c.FeInicial;

        pr[8] = new SqlParameter("FeFinal", SqlDbType.VarChar, 8);
        pr[8].Value = c.FeFinal;
        return SqlHelper.ObtenerDR(cn, "Urbano.USP_CREDITO_SELALL", pr);
    }


    public SqlDataReader GetAll2(SqlConnection cn, CreditoModel c)
    {
        SqlParameter[] pr = new SqlParameter[7];
        pr[0] = new SqlParameter("CoEmpresa", SqlDbType.Int);
        pr[0].Value = EnuCommon.EMPRESA_DEFAULT;
        pr[1] = new SqlParameter("CoProyecto", SqlDbType.Int);
        pr[1].Value = c.CoProyecto;
        pr[2] = new SqlParameter("CoEtapa", SqlDbType.Int);
        pr[2].Value = c.CoEtapa;
        pr[3] = new SqlParameter("NoManzana", SqlDbType.VarChar, 2);
        pr[3].Value = c.NoManzana;
        pr[4] = new SqlParameter("CoLote", SqlDbType.Int);
        pr[4].Value = c.Lote.CoLote;
        pr[5] = new SqlParameter("NoInputSearch", SqlDbType.VarChar, 150);
        pr[5].Value = c.NoInputSearch;

        pr[6] = new SqlParameter("CoEstReg", SqlDbType.Int);
        pr[6].Value = c.CoEstReg;
        return SqlHelper.ObtenerDR(cn, "Urbano.USP_CREDITO_SELALL2", pr);
    }


    public SqlDataReader RptAll(SqlConnection cn, CreditoModel c)
    {
        SqlParameter[] pr = new SqlParameter[10];
        pr[0] = new SqlParameter("CoEmpresa", SqlDbType.Int);
        pr[0].Value = EnuCommon.EMPRESA_DEFAULT;
        pr[1] = new SqlParameter("CoProyecto", SqlDbType.Int);
        pr[1].Value = c.CoProyecto;
        pr[2] = new SqlParameter("CoEtapa", SqlDbType.Int);
        pr[2].Value = c.CoEtapa;
        pr[3] = new SqlParameter("NoManzana", SqlDbType.VarChar, 2);
        pr[3].Value = c.NoManzana;
        pr[4] = new SqlParameter("CoLote", SqlDbType.Int);
        pr[4].Value = c.Lote?.CoLote;
        pr[5] = new SqlParameter("NoInputSearch", SqlDbType.VarChar, 150);
        pr[5].Value = c.NoInputSearch;

        pr[6] = new SqlParameter("CoEstReg", SqlDbType.Int);
        pr[6].Value = c.CoEstReg;

        pr[7] = new SqlParameter("FeInicial", SqlDbType.VarChar, 8);
        pr[7].Value = c.FeInicial;

        pr[8] = new SqlParameter("FeFinal", SqlDbType.VarChar, 8);
        pr[8].Value = c.FeFinal;

        pr[9] = new SqlParameter("CoCliente", SqlDbType.Int);
        pr[9].Value = c.CoCliente;
        return SqlHelper.ObtenerDR(cn, "Urbano.USP_CREDITO_RPTALL", pr);
    }
    public SqlDataReader RptAll2(SqlConnection cn, CreditoModel c)
    {
        SqlParameter[] pr = new SqlParameter[7];
        pr[0] = new SqlParameter("CoEmpresa", SqlDbType.Int);
        pr[0].Value = EnuCommon.EMPRESA_DEFAULT;
        pr[1] = new SqlParameter("CoProyecto", SqlDbType.Int);
        pr[1].Value = c.CoProyecto;
        pr[2] = new SqlParameter("CoEtapa", SqlDbType.Int);
        pr[2].Value = c.CoEtapa;
        pr[3] = new SqlParameter("NoManzana", SqlDbType.VarChar, 2);
        pr[3].Value = c.NoManzana;
        pr[4] = new SqlParameter("CoLote", SqlDbType.Int);
        pr[4].Value = c.Lote.CoLote;
        pr[5] = new SqlParameter("NoInputSearch", SqlDbType.VarChar, 150);
        pr[5].Value = c.NoInputSearch;

        pr[6] = new SqlParameter("CoEstReg", SqlDbType.Int);
        pr[6].Value = c.CoEstReg;
        return SqlHelper.ObtenerDR(cn, "Urbano.USP_CREDITO_RPTALL2", pr);
    }

    public SqlDataReader GetById(SqlConnection cn, CreditoModel c)
    {
        SqlParameter[] pr = new SqlParameter[3];
        pr[0] = new SqlParameter("CoEmpresa", SqlDbType.Int);
        pr[0].Value = EnuCommon.EMPRESA_DEFAULT;
        pr[1] = new SqlParameter("CoCredito", SqlDbType.Int);
        pr[1].Value = c.CoCredito;
        return SqlHelper.ObtenerDR(cn, "Urbano.USP_CREDITO_SELBYID", pr);
    }

}