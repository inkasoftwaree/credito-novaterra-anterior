using Mozo.Model.Seguridad;
using Mozo.SeguridadData.Login;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	14/11/2022	Created
///</history>
namespace Mozo.SeguridadBusiness.Login;

public class PaginaBusiness : IDisposable
{
    PaginaData data;

    public PaginaBusiness()
    {
        data = new PaginaData();
    }
    public void Dispose() => data.Dispose();

    public IEnumerable<PaginaModel> GetAllPagina(PaginaModel c) => data.GetAllPagina(c);


    public IEnumerable<PaginaFlotanteModel> GetAllPaginaFlotante(PaginaFlotanteModel c) => data.GetAllPaginaFlotante(c);


    public IEnumerable<SubPaginaModel> GetAllSubPagina(SubPaginaModel c) => data.GetAllSubPagina(c);
    public IEnumerable<ServicioWebModel> GetAllServicioWeb(ServicioWebModel c) => data.GetAllServicioWeb(c);
}