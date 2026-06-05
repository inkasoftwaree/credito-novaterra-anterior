using Microsoft.Data.SqlClient;
using Mozo.Comun.Data;
using Mozo.Comun.Helper.Global;
using Mozo.MaestroData;
using Mozo.Model.Maestro;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	14/11/2022	Created
///</history>
namespace Mozo.MaestroBusiness;
public class TipoBusiness : SqlBaseBussines
{
    TipoData data;

    public List<TipoModel> GetAllActive(TipoModel c)
    {
        List<TipoModel> r = new List<TipoModel>();
        SqlConnection cn = new SqlConnection(RecaudacionSchema);
        SqlDataReader? dr = null;
        try
        {
            dr = data.GetAllActive(cn, c);
            while (dr.Read())
            {
                TipoModel i = new TipoModel();
                i.CoTipo = dr.Num("CoTipo");
                i.CoEmpresa = dr.Num("CoEmpresa");
                i.NuOrden = dr.Num("NuOrden");
                i.NoTipo = dr.Text("NoTipo");
                i.NoSigla = dr.Text("NoSigla");
                i.NoValor = dr.Text("NoValor");
                i.FlDefault = dr.Num("FlDefault");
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


    public TipoBusiness()
    {
        data = new TipoData();
    }

    //Destruir Objetos
    bool disposed = false;
    protected override void Dispose(bool disposing)
    {
        if (disposed) return;
        if (disposing)
        {
            data = new TipoData();
        }
        disposed = true;
        base.Dispose(disposing);
    }

    ~TipoBusiness() { Dispose(false); }
}