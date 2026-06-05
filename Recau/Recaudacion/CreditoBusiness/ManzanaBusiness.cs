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
public class ManzanaBusiness : SqlBaseBussines
{
    ManzanaData data;

    public List<ManzanaModel> GetAllActive(ManzanaModel c)
    {
        List<ManzanaModel> r = new List<ManzanaModel>();
        SqlConnection cn = new SqlConnection(RecaudacionSchema);
        SqlDataReader? dr = null;
        try
        {
            dr = data.GetAllActive(cn, c);
            while (dr.Read())
            {
                ManzanaModel i = new ManzanaModel();
                i.CoEmpresa = dr.Num("CoEmpresa");
                i.CoManzana = dr.Num("CoManzana");
                i.CoProyecto = dr.Num("CoProyecto");
                i.CoEtapa = dr.Num("CoEtapa");
                i.NoManzana = dr.Text("NoManzana");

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


    public ManzanaBusiness()
    {
        data = new ManzanaData();
    }

    //Destruir Objetos
    bool disposed = false;
    protected override void Dispose(bool disposing)
    {
        if (disposed) return;
        if (disposing)
        {
            data = new ManzanaData();
        }
        disposed = true;
        base.Dispose(disposing);
    }

    ~ManzanaBusiness() { Dispose(false); }
}