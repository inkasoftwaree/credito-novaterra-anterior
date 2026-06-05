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
public class DocTipoPagoBusiness : SqlBaseBussines
{
    DocTipoPagoData data;
    public int Insert(DocTipoPagoModel c)
    {
        return data.Insert(c);
    }

    public void Update(DocTipoPagoModel c)
    {
        data.Update(c);
    }

    public void Delete(DocTipoPagoModel c)
    {
        data.Delete(c);
    }

    public List<DocTipoPagoModel> GetAll(DocTipoPagoModel c)
    {
        List<DocTipoPagoModel> r = new List<DocTipoPagoModel>();
        SqlConnection cn = new SqlConnection(RecaudacionSchema);
        SqlDataReader? dr = null;
        try
        {
            dr = data.GetAll(cn, c);
            while (dr.Read())
            {
                DocTipoPagoModel i = new DocTipoPagoModel();
                i.CoEmpresa = dr.Num("CoEmpresa");
                i.CoDocTipoPago = dr.Num("CoDocTipoPago");
                i.CoDocPago = dr.Num("CoDocPago");
                i.CoTipoPago = dr.Num("CoTipoPago");
                i.NuTipoPago = dr.Num("NuTipoPago");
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

    public DocTipoPagoModel GetById(DocTipoPagoModel c)
    {
        DocTipoPagoModel? i = null;
        SqlConnection cn = new SqlConnection(RecaudacionSchema);
        SqlDataReader? dr = null;
        try
        {
            dr = data.GetById(cn, c);
            if (dr.Read())
            {
                i = new DocTipoPagoModel();
                i.CoEmpresa = dr.Num("CoEmpresa");
                i.CoDocTipoPago = dr.Num("CoDocTipoPago");
                i.CoDocPago = dr.Num("CoDocPago");
                i.CoTipoPago = dr.Num("CoTipoPago");
                i.NuTipoPago = dr.Num("NuTipoPago");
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

    public DocTipoPagoBusiness()
    {
        data = new DocTipoPagoData();
    }

    //Destruir Objetos
    bool disposed = false;
    protected override void Dispose(bool disposing)
    {
        if (disposed) return;
        if (disposing)
        {
            data = new DocTipoPagoData();
        }
        disposed = true;
        base.Dispose(disposing);
    }

    ~DocTipoPagoBusiness() { Dispose(false); }
}