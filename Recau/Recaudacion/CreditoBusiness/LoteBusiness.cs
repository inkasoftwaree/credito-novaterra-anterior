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
public class LoteBusiness : SqlBaseBussines
{
    LoteData data;

    public List<LoteModel> GetAllActiveByManzana(LoteModel c)
    {
        List<LoteModel> r = new List<LoteModel>();
        SqlConnection cn = new SqlConnection(RecaudacionSchema);
        SqlDataReader? dr = null;
        try
        {
            dr = data.GetAllActiveByManzana(cn, c);
            while (dr.Read())
            {
                LoteModel i = new LoteModel();
                i.CoLote = dr.Num("CoLote");
                i.NuLote = dr.Num("NuLote");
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

    public List<LoteModel> GetAllActive(LoteModel c)
    {
        List<LoteModel> r = new List<LoteModel>();
        SqlConnection cn = new SqlConnection(RecaudacionSchema);
        SqlDataReader? dr = null;
        try
        {
            dr = data.GetAllActive(cn, c);
            while (dr.Read())
            {
                LoteModel i = new LoteModel();
                i.CoLote = dr.Num("CoLote");
                i.NuLote = dr.Num("NuLote");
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

    public LoteBusiness()
    {
        data = new LoteData();
    }

    //Destruir Objetos
    bool disposed = false;
    protected override void Dispose(bool disposing)
    {
        if (disposed) return;
        if (disposing)
        {
            data = new LoteData();
        }
        disposed = true;
        base.Dispose(disposing);
    }

    ~LoteBusiness() { Dispose(false); }
}