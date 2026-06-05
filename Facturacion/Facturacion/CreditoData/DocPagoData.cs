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
public class DocPagoData : SqlBaseData
{
    public DocPagoData() : base("Urbano") { }
    public int Insert(DocPagoModel c)
    {
        SqlParameter[] pr = new SqlParameter[22];
        pr[0] = new SqlParameter("CoEmpresa", SqlDbType.Int);
        pr[0].Value = EnuCommon.EMPRESA_DEFAULT;
        pr[1] = new SqlParameter("CoProyecto", SqlDbType.Int);
        pr[1].Value = c.CoProyecto;
        pr[2] = new SqlParameter("CoDocPago", SqlDbType.Int);
        pr[2].Direction = ParameterDirection.InputOutput;
        pr[2].Value = c.CoDocPago;
        pr[3] = new SqlParameter("CoTipoDocumento", SqlDbType.Int);
        pr[3].Value = c.CoTipoDocumento;
        pr[4] = new SqlParameter("CoCredito", SqlDbType.Int);
        pr[4].Value = c.CoCredito;
        pr[5] = new SqlParameter("FeOperacion", SqlDbType.VarChar, 8);
        pr[5].Value = c.FeOperacion;
        pr[6] = new SqlParameter("CoMedioPago", SqlDbType.Int);
        pr[6].Value = c.CoMedioPago;
        pr[7] = new SqlParameter("CoBanco", SqlDbType.Int);
        pr[7].Value = c.CoBanco;
        pr[8] = new SqlParameter("NuOperacion", SqlDbType.VarChar, 100);
        pr[8].Value = c.NuOperacion;
        pr[9] = new SqlParameter("CoDocumentoTributario", SqlDbType.Int);
        pr[9].Value = c.CoDocumentoTributario;
        pr[10] = new SqlParameter("FeDocumento", SqlDbType.VarChar, 8);
        pr[10].Value = c.FeDocumento;
        pr[11] = new SqlParameter("NuDocumento", SqlDbType.VarChar, 100);
        pr[11].Value = c.NuDocumento;
        pr[12] = new SqlParameter("NuDocumentoCredito", SqlDbType.VarChar, 100);
        pr[12].Value = c.NuDocumentoCredito;

        pr[13] = new SqlParameter("FeDocumentoCredito", SqlDbType.VarChar, 8);
        pr[13].Value = c.FeDocumentoCredito;

        pr[14] = new SqlParameter("TxDescripcion", SqlDbType.VarChar, 400);
        pr[14].Value = c.TxDescripcion;
        pr[15] = new SqlParameter("NuSubOperacion", SqlDbType.VarChar, 100);
        pr[15].Value = c.NuSubOperacion;

        pr[16] = new SqlParameter("SsMonto", SqlDbType.Decimal);
        pr[16].Value = c.SsMonto;

        pr[17] = new SqlParameter("CoTipoPago", SqlDbType.Int);
        pr[17].Value = c.CoTipoPago;

        pr[18] = new SqlParameter("NuPagoInicial", SqlDbType.Int);
        pr[18].Value = c.NuPagoInicial;

        pr[19] = new SqlParameter("NuPagoFinal", SqlDbType.Int);
        pr[19].Value = c.NuPagoFinal;

        pr[20] = new SqlParameter("CoEstReg", SqlDbType.Int);
        pr[20].Value = c.CoEstReg;

        pr[21] = new SqlParameter("CoUsuCre", SqlDbType.Int, 4);
        pr[21].Value = EnuCommon.USER_DEFAULT;
        SqlHelper.EjecutarQR("USP_DOCPAGO_INSERT", pr);
        return (int)pr[2].Value;
    }

    public void Update(DocPagoModel c)
    {
        SqlParameter[] pr = new SqlParameter[22];
        pr[0] = new SqlParameter("CoEmpresa", SqlDbType.Int);
        pr[0].Value = EnuCommon.EMPRESA_DEFAULT;
        pr[1] = new SqlParameter("CoProyecto", SqlDbType.Int);
        pr[1].Value = c.CoProyecto;
        pr[2] = new SqlParameter("CoDocPago", SqlDbType.Int);
        pr[2].Value = c.CoDocPago;
        pr[3] = new SqlParameter("CoTipoDocumento", SqlDbType.Int);
        pr[3].Value = c.CoTipoDocumento;
        pr[4] = new SqlParameter("CoCredito", SqlDbType.Int);
        pr[4].Value = c.CoCredito;
        pr[5] = new SqlParameter("FeOperacion", SqlDbType.VarChar, 8);
        pr[5].Value = c.FeOperacion;
        pr[6] = new SqlParameter("CoMedioPago", SqlDbType.Int);
        pr[6].Value = c.CoMedioPago;
        pr[7] = new SqlParameter("CoBanco", SqlDbType.Int);
        pr[7].Value = c.CoBanco;
        pr[8] = new SqlParameter("NuOperacion", SqlDbType.VarChar, 100);
        pr[8].Value = c.NuOperacion;
        pr[9] = new SqlParameter("CoDocumentoTributario", SqlDbType.Int);
        pr[9].Value = c.CoDocumentoTributario;
        pr[10] = new SqlParameter("FeDocumento", SqlDbType.VarChar, 8);
        pr[10].Value = c.FeDocumento;
        pr[11] = new SqlParameter("NuDocumento", SqlDbType.VarChar, 100);
        pr[11].Value = c.NuDocumento;
        pr[12] = new SqlParameter("NuDocumentoCredito", SqlDbType.VarChar, 100);
        pr[12].Value = c.NuDocumentoCredito;

        pr[13] = new SqlParameter("FeDocumentoCredito", SqlDbType.VarChar, 8);
        pr[13].Value = c.FeDocumentoCredito;

        pr[14] = new SqlParameter("TxDescripcion", SqlDbType.VarChar, 400);
        pr[14].Value = c.TxDescripcion;
        pr[15] = new SqlParameter("NuSubOperacion", SqlDbType.VarChar, 100);
        pr[15].Value = c.NuSubOperacion;

        pr[16] = new SqlParameter("SsMonto", SqlDbType.Decimal);
        pr[16].Value = c.SsMonto;

        pr[17] = new SqlParameter("CoTipoPago", SqlDbType.Int);
        pr[17].Value = c.CoTipoPago;

        pr[18] = new SqlParameter("NuPagoInicial", SqlDbType.Int);
        pr[18].Value = c.NuPagoInicial;

        pr[19] = new SqlParameter("NuPagoFinal", SqlDbType.Int);
        pr[19].Value = c.NuPagoFinal;

        pr[20] = new SqlParameter("CoEstReg", SqlDbType.Int);
        pr[20].Value = c.CoEstReg;


        pr[21] = new SqlParameter("CoUsuMod", SqlDbType.Int, 4);
        pr[21].Value = EnuCommon.USER_DEFAULT;
        SqlHelper.EjecutarQR("USP_DOCPAGO_UPDATE", pr);
    }



    public void Delete(DocPagoModel c)
    {
        SqlParameter[] pr = new SqlParameter[3];
        pr[0] = new SqlParameter("CoEmpresa", SqlDbType.Int);
        pr[0].Value = EnuCommon.EMPRESA_DEFAULT;
        pr[1] = new SqlParameter("CoDocPago", SqlDbType.Int);
        pr[1].Value = c.CoDocPago;
        pr[2] = new SqlParameter("CoUsuEli", SqlDbType.Int, 4);
        pr[2].Value = EnuCommon.USER_DEFAULT;
        SqlHelper.EjecutarQR("USP_DOCPAGO_DELETE", pr);
    }

    public SqlDataReader GetAll(SqlConnection cn, DocPagoModel c)
    {
        SqlParameter[] pr = new SqlParameter[2];
        pr[0] = new SqlParameter("CoEmpresa", SqlDbType.Int);
        pr[0].Value = EnuCommon.EMPRESA_DEFAULT;
        pr[1] = new SqlParameter("CoCredito", SqlDbType.Int);
        pr[1].Value = c.CoCredito;
        return SqlHelper.ObtenerDR(cn, "USP_DOCPAGO_SELALL", pr);
    }

    public SqlDataReader GetById(SqlConnection cn, DocPagoModel c)
    {
        SqlParameter[] pr = new SqlParameter[2];
        pr[0] = new SqlParameter("CoEmpresa", SqlDbType.Int);
        pr[0].Value = EnuCommon.EMPRESA_DEFAULT;
        pr[1] = new SqlParameter("CoDocPago", SqlDbType.Int);
        pr[1].Value = c.CoDocPago;
        return SqlHelper.ObtenerDR(cn, "USP_DOCPAGO_SELBYID", pr);
    }

    public SqlDataReader GetByOperacion(SqlConnection cn, DocPagoModel c)
    {
        SqlParameter[] pr = new SqlParameter[5];
        pr[0] = new SqlParameter("CoEmpresa", SqlDbType.Int);
        pr[0].Value = EnuCommon.EMPRESA_DEFAULT;
        pr[1] = new SqlParameter("CoBanco", SqlDbType.Int);
        pr[1].Value = c.CoBanco;

        pr[2] = new SqlParameter("FeOperacion", SqlDbType.VarChar, 8);
        pr[2].Value = c.FeOperacion;

        pr[3] = new SqlParameter("NuOperacion", SqlDbType.VarChar, 100);
        pr[3].Value = c.NuOperacion;

        pr[4] = new SqlParameter("NuSubOperacion", SqlDbType.VarChar, 100);
        pr[4].Value = c.NuSubOperacion;
        return SqlHelper.ObtenerDR(cn, "USP_DOCPAGO_SELBYOPERACION", pr);
    }

}