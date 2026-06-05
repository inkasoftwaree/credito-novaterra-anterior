using Mozo.Model.Seguridad;
using Mozo.SeguridadData;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	14/11/2022	Created
///</history>
namespace Mozo.SeguridadBusiness;

public class PaginaBusiness : IDisposable
{
    PaginaData data;

    public PaginaBusiness()
    {
        data = new PaginaData();
    }
    public void Dispose() => data.Dispose();

    public int Insert(PaginaModel c) => data.Insert(c);
    public int Update(PaginaModel c) => data.Update(c);
    public int UpdateState(PaginaModel c) => data.UpdateState(c);

    public int Delete(PaginaModel c) => data.Delete(c);
    public PaginaModel GetById(PaginaModel c) => data.GetById(c);
    public IEnumerable<PaginaModel> GetAllPagina(PaginaModel c) => data.GetAllPagina(c);
    public IEnumerable<PaginaFlotanteModel> GetAllPaginaFlotante(PaginaFlotanteModel c) => data.GetAllPaginaFlotante(c);
    public IEnumerable<SubPaginaModel> GetAllSubPagina(SubPaginaModel c) => data.GetAllSubPagina(c);
    public IEnumerable<ServicioWebModel> GetAllServicioWeb(ServicioWebModel c) => data.GetAllServicioWeb(c);

    public IEnumerable<PaginaModel> GetAllPaginaActivo(PaginaModel c) => data.GetAllPaginaActivo(c);
    public IEnumerable<PaginaFlotanteModel> GetAllPaginaFlotanteActivo(PaginaFlotanteModel c) => data.GetAllPaginaFlotanteActivo(c);
    public IEnumerable<SubPaginaModel> GetAllSubPaginaActivo(SubPaginaModel c) => data.GetAllSubPaginaActivo(c);
    public IEnumerable<ServicioWebModel> GetAllServicioWebActivo(ServicioWebModel c) => data.GetAllServicioWebActivo(c);
}