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
public class CambioTituloBusiness : SqlBaseBussines
{
    CambioTituloData data;
    public int Insert(CambioTituloModel c)
    {
        return data.Insert(c);
    }

    //public void Update(CambioTituloModel c)
    //{
    //    data.Update(c);
    //}

    public void Delete(CambioTituloModel c)
    {
        data.Delete(c);
    }

    public List<CambioTituloModel> GetAll(CambioTituloModel c)
    {
        List<CambioTituloModel> r = new List<CambioTituloModel>();
        SqlConnection cn = new SqlConnection(RecaudacionSchema);
        SqlDataReader? dr = null;
        try
        {
            dr = data.GetAll(cn, c);
            while (dr.Read())
            {
                CambioTituloModel i = new CambioTituloModel();
                i.CoEmpresa = dr.Num("CoEmpresa");
                i.CoCambioTitulo = dr.Num("CoCambioTitulo");
                i.CoProyecto = dr.Num("CoProyecto");
                i.CoCredito = dr.Num("CoCredito");
                i.CoClienteAntes = dr.Num("CoClienteAntes");
                i.NoClienteAntes = dr.Text("NoClienteAntes");
                i.CoClienteDespues = dr.Num("CoClienteDespues");
                i.NoClienteDespues = dr.Text("NoClienteDespues");
                i.CoEstReg = dr.Num("CoEstReg");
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

    public CambioTituloModel GetById(CambioTituloModel c)
    {
        CambioTituloModel? i = null;
        SqlConnection cn = new SqlConnection(RecaudacionSchema);
        SqlDataReader? dr = null;
        try
        {
            dr = data.GetById(cn, c);
            if (dr.Read())
            {
                i = new CambioTituloModel();
                i.CoEmpresa = dr.Num("CoEmpresa");
                i.CoCambioTitulo = dr.Num("CoCambioTitulo");
                i.CoProyecto = dr.Num("CoProyecto");
                i.CoCredito = dr.Num("CoCredito");
                i.CoClienteAntes = dr.Num("CoClienteAntes");
                i.NoClienteAntes = dr.Text("NoClienteAntes");
                i.CoClienteDespues = dr.Num("CoClienteDespues");
                i.NoClienteDespues = dr.Text("NoClienteDespues");
                i.CoEstReg = dr.Num("CoEstReg");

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

    public CambioTituloBusiness()
    {
        data = new CambioTituloData();
    }

    //Destruir Objetos
    bool disposed = false;
    protected override void Dispose(bool disposing)
    {
        if (disposed) return;
        if (disposing)
        {
            data = new CambioTituloData();
        }
        disposed = true;
        base.Dispose(disposing);
    }

    ~CambioTituloBusiness() { Dispose(false); }
}