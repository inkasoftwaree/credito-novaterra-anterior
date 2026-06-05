using Microsoft.Data.SqlClient;
using Mozo.Comun.Data;
using Mozo.Comun.Helper.Global;
using Mozo.Model.Urbano;
using Mozo.UrbanoData;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	14/11/2022	Created
///</history>
namespace Mozo.UrbanoBusiness;
public class DocPagoBusiness : SqlBaseBussines
{
    DocPagoData data;
    public int Insert(DocPagoModel c)
    {
        return data.Insert(c);
    }

    public void Update(DocPagoModel c)
    {
        data.Update(c);
    }

    public void Delete(DocPagoModel c)
    {
        data.Delete(c);
    }

    public List<DocPagoModel> GetAll(DocPagoModel c)
    {
        List<DocPagoModel> r = new List<DocPagoModel>();
        SqlConnection cn = new SqlConnection(RecaudacionSchema);
        SqlDataReader? dr = null;
        try
        {
            dr = data.GetAll(cn, c);
            while (dr.Read())
            {
                DocPagoModel i = new DocPagoModel();
                i.CoEmpresa = dr.Num("CoEmpresa");
                i.CoProyecto = dr.Num("CoProyecto");
                i.CoDocPago = dr.Num("CoDocPago");
                i.CoTipoDocumento = dr.Num("CoTipoDocumento");
                i.CoCredito = dr.Num("CoCredito");
                i.FeOperacion = dr.Text("FeOperacion");
                i.CoMedioPago = dr.Num("CoMedioPago");
                i.CoBanco = dr.Num("CoBanco");
                i.NuOperacion = dr.Text("NuOperacion");
                i.CoDocumentoTributario = dr.Num("CoDocumentoTributario");
                i.NoTipoDocumentoTributario = dr.Text("NoTipoDocumentoTributario");
                i.FeDocumento = dr.Text("FeDocumento");
                i.NuDocumento = dr.Text("NuDocumento");
                i.TxDescripcion = dr.Text("TxDescripcion");
                i.NoExtension = dr.Text("NoExtension");
                i.NoArchivo = dr.Text("NoArchivo");
                i.NuSubOperacion = dr.Text("NuSubOperacion");
                i.NoBanco = dr.Text("NoBanco");
                i.SsMonto = dr.Deci("SsMonto");

                i.NuDocumentoCredito = dr.Text("NuDocumentoCredito");
                i.FeDocumentoCredito = dr.Text("FeDocumentoCredito");
                i.CoTipoPago = dr.Num("CoTipoPago");
                i.NuPagoInicial = dr.Num("NuPagoInicial")??0;
                i.NuPagoFinal = dr.Num("NuPagoFinal")??0;
                i.CoEstReg = dr.Num("CoEstReg");

                i.NoEstReg = dr.Text("NoEstReg");
                i.NoTipoPago = dr.Text("NoTipoPago");


                r.Add(i);
            }
            return r;
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            pCloseDR(cn, dr);
        }
    }

    public DocPagoModel GetById(DocPagoModel c)
    {
        DocPagoModel? i = null;
        SqlConnection cn = new SqlConnection(RecaudacionSchema);
        SqlDataReader? dr = null;
        try
        {
            dr = data.GetById(cn, c);
            if (dr.Read())
            {
                i = new DocPagoModel();
                i.CoEmpresa = dr.Num("CoEmpresa");
                i.CoProyecto = dr.Num("CoProyecto");
                i.CoDocPago = dr.Num("CoDocPago");
                i.CoTipoDocumento = dr.Num("CoTipoDocumento");
                i.CoCredito = dr.Num("CoCredito");
                i.FeOperacion = dr.Text("FeOperacion");
                i.CoMedioPago = dr.Num("CoMedioPago");
                i.CoBanco = dr.Num("CoBanco");
                i.NuOperacion = dr.Text("NuOperacion");
                i.CoDocumentoTributario = dr.Num("CoDocumentoTributario");
                i.FeDocumento = dr.Text("FeDocumento");
                i.NuDocumento = dr.Text("NuDocumento");
                i.TxDescripcion = dr.Text("TxDescripcion");
                i.NoExtension = dr.Text("NoExtension");
                i.NoArchivo = dr.Text("NoArchivo");
                i.NuSubOperacion = dr.Text("NuSubOperacion");
                i.SsMonto = dr.Deci("SsMonto");

                i.NuDocumentoCredito = dr.Text("NuDocumentoCredito");
                i.FeDocumentoCredito = dr.Text("FeDocumentoCredito");
                i.CoTipoPago = dr.Num("CoTipoPago");
                i.NuPagoInicial = dr.Num("NuPagoInicial")??0;
                i.NuPagoFinal = dr.Num("NuPagoFinal") ?? 0;
                i.CoEstReg = dr.Num("CoEstReg");

                i.NoEstReg = dr.Text("NoEstReg");
                i.NoTipoPago = dr.Text("NoTipoPago");
            }
            return i;
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            pCloseDR(cn, dr);
        }
    }
    public DocPagoModel GetByOperacion(DocPagoModel c)
    {
        DocPagoModel? i = null;
        SqlConnection cn = new SqlConnection(RecaudacionSchema);
        SqlDataReader? dr = null;
        try
        {
            dr = data.GetByOperacion(cn, c);
            if (dr.Read())
            {
                i = new DocPagoModel();
                i.CoEmpresa = dr.Num("CoEmpresa");
                i.CoProyecto = dr.Num("CoProyecto");
                i.CoDocPago = dr.Num("CoDocPago");
            }
            return i;
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            pCloseDR(cn, dr);
        }
    }
    public DocPagoBusiness()
    {
        data = new DocPagoData();
    }

    //Destruir Objetos
    bool disposed = false;
    protected override void Dispose(bool disposing)
    {
        if (disposed) return;
        if (disposing)
        {
            data = new DocPagoData();
        }
        disposed = true;
        base.Dispose(disposing);
    }

    ~DocPagoBusiness() { Dispose(false); }
}