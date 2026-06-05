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
public class TipoGeneralBusiness : SqlBaseBussines
{
    TipoGeneralData data;

    public List<TipoGeneralModel> GetAllActive(TipoGeneralModel c)
    {
        List<TipoGeneralModel> r = new List<TipoGeneralModel>();
        SqlConnection cn = new SqlConnection(RecaudacionSchema);
        SqlDataReader? dr = null;
        try
        {
            dr = data.GetAllActive(cn, c);
            while (dr.Read())
            {
                TipoGeneralModel i = new TipoGeneralModel();
                i.CoTipo = dr.Num("CoTipo");
                i.NuOrden = dr.Num("NuOrden");
                i.NoTipo = dr.Text("NoTipo");
                i.NoSigla = dr.Text("NoSigla");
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


    public TipoGeneralBusiness()
    {
        data = new TipoGeneralData();
    }

    //Destruir Objetos
    bool disposed = false;
    protected override void Dispose(bool disposing)
    {
        if (disposed) return;
        if (disposing)
        {
            data = new TipoGeneralData();
        }
        disposed = true;
        base.Dispose(disposing);
    }

    ~TipoGeneralBusiness() { Dispose(false); }
}