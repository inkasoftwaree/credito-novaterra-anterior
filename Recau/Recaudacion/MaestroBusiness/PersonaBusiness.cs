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
public class PersonaBusiness : SqlBaseBussines
{
    PersonaData data;

    public List<PersonaModel> GetAllActive(PersonaModel c)
    {
        List<PersonaModel> r = new List<PersonaModel>();
        SqlConnection cn = new SqlConnection(RecaudacionSchema);
        SqlDataReader? dr = null;
        try
        {
            dr = data.GetAllActive(cn, c);
            while (dr.Read())
            {
                PersonaModel i = new PersonaModel();
                i.CoEmpresa = dr.Num("CoEmpresa");
                i.CoPersona = dr.Num("CoPersona");
                i.NoTipoDocumentoSigla = dr.Text("NoTipoDocumentoSigla");
                i.Area = new();
                i.Area.NoArea = dr.Text("Area.NoArea");
                i.Area.NoSigla = dr.Text("Area.NoSigla");
                i.CoEntidad = dr.Num("CoEntidad");

                i.Entidad = new();
                i.Entidad.NoEntidad = dr.Text("Entidad.NoEntidad");

                i.Cargo = new();
                i.Cargo.NoCargo = dr.Text("Cargo.NoCargo");


                i.NuDocumento = dr.Text("NuDocumento");
                i.NoPersona = dr.Text("NoPersona");
                i.NoApellidoP = dr.Text("NoApellidoP");
                i.NoApellidoM = dr.Text("NoApellidoM");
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


    public PersonaBusiness()
    {
        data = new PersonaData();
    }

    //Destruir Objetos
    bool disposed = false;
    protected override void Dispose(bool disposing)
    {
        if (disposed) return;
        if (disposing)
        {
            data = new PersonaData();
        }
        disposed = true;
        base.Dispose(disposing);
    }

    ~PersonaBusiness() { Dispose(false); }
}