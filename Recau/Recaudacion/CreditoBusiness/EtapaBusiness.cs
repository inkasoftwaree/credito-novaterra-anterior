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
public class EtapaBusiness : SqlBaseBussines
{
    EtapaData data;

    public List<EtapaModel> GetAllActive(EtapaModel c)
    {
        List<EtapaModel> r = new List<EtapaModel>();
        SqlConnection cn = new SqlConnection(RecaudacionSchema);
        SqlDataReader? dr = null;
        try
        {
            dr = data.GetAllActive(cn, c);
            while (dr.Read())
            {
                EtapaModel i = new EtapaModel();
                i.CoEtapa = dr.Num("CoEtapa");
                i.CoEmpresa = dr.Num("CoEmpresa");
                i.CoProyecto = dr.Num("CoProyecto");
                i.NoEtapa = dr.Text("NoEtapa");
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


    public EtapaBusiness()
    {
        data = new EtapaData();
    }

    //Destruir Objetos
    bool disposed = false;
    protected override void Dispose(bool disposing)
    {
        if (disposed) return;
        if (disposing)
        {
            data = new EtapaData();
        }
        disposed = true;
        base.Dispose(disposing);
    }

    ~EtapaBusiness() { Dispose(false); }
}