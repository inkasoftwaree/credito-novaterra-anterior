using Mozo.Comun.Helper.Global;
using Mozo.Comun.Helper.util;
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
public class MenuBusiness : IDisposable
{
    MenuData data;

    public MenuBusiness()
    {
        data = new MenuData();
    }
    public void Dispose() => data.Dispose();
    public int Insert(MenuModel c) => data.Insert(c);
    public int Update(MenuModel c) => data.Update(c);
    public int UpdateState(MenuModel c) => data.UpdateState(c);
    public int Delete(MenuModel c) => data.Delete(c);
    public IEnumerable<MenuModel> GetAll(MenuModel c) => data.GetAll(c);

    public IEnumerable<MenuModel> GetAllMenuAndPagina(
       MenuModel c)
    {
        PaginaBusiness bPagina = new();

        List<MenuModel>? MenuCol = null;
        List<PaginaModel>? PaginaCol = null;
        List<SubPaginaModel>? SubPaginaCol = null;
        List<PaginaFlotanteModel>? PaginaFlotanteCol = null;
        List<ServicioWebModel>? ServicioWebCol = null;
        if (c.CoEstReg == 1)
        {
            MenuCol = data.GetAllActivo(c).ToList();
            PaginaCol = bPagina.GetAllPaginaActivo(new PaginaModel { CoModulo = c.CoModulo }).ToList();
            SubPaginaCol = bPagina.GetAllSubPaginaActivo(new SubPaginaModel { CoModulo = c.CoModulo }).ToList();
            PaginaFlotanteCol = bPagina.GetAllPaginaFlotanteActivo(new PaginaFlotanteModel { CoModulo = c.CoModulo }).ToList();
            ServicioWebCol = bPagina.GetAllServicioWebActivo(new ServicioWebModel { CoModulo = c.CoModulo }).ToList();
        }
        else
        {
            MenuCol = data.GetAll(c).ToList();
            PaginaCol = bPagina.GetAllPagina(new PaginaModel { CoModulo = c.CoModulo }).ToList().ToList();
            SubPaginaCol = bPagina.GetAllSubPagina(new SubPaginaModel { CoModulo = c.CoModulo }).ToList();
            PaginaFlotanteCol = bPagina.GetAllPaginaFlotante(new PaginaFlotanteModel { CoModulo = c.CoModulo }).ToList();
            ServicioWebCol = bPagina.GetAllServicioWeb(new ServicioWebModel { CoModulo = c.CoModulo }).ToList();
        }

        MenuCol.Sort(new Sorter<MenuModel>("NuOrden"));
        PaginaCol.Sort(new Sorter<PaginaModel>("NuOrden, NoArea, NoControlador, NoAccion, NoParametro"));
        SubPaginaCol.Sort(new Sorter<SubPaginaModel>("NuOrden, NoArea, NoControlador, NoAccion, NoParametro"));
        PaginaFlotanteCol.Sort(
            new Sorter<PaginaFlotanteModel>("NuOrden, NoArea, NoControlador, NoAccion, NoParametro"));
        ServicioWebCol.Sort(new Sorter<ServicioWebModel>("NuOrden, NoArea, NoControlador, NoAccion, NoParametro"));

        //PaginaAllCol = PaginaAllCol.OrderBy(x => x.CoTipoPagina).ThenBy(x => x.NuOrden).ThenBy(x => x.NoArea).ThenBy(x => x.NoControlador).ThenBy(x => x.NoAccion).ThenBy(x => x.NoParametro).ToList();
        foreach (var Menu in MenuCol)
        {
            // Menu.PaginalCol = PaginaCol.FindAll(x => x.CoMenu == Menu.CoMenu && (x.CoPaginaPadre == 0 || x.CoPaginaPadre == null) );
            Menu.PaginalCol = PaginaCol.FindAll(x =>
                x.CoMenu == Menu.CoMenu && x.CoTipoPagina == 1 && (x.CoPaginaPadre == 0 || x.CoPaginaPadre == null));

            foreach (var Pagina in Menu.PaginalCol)
            {
                Pagina.SubPaginaCol =
                    SubPaginaCol.FindAll(x => x.CoMenu == Pagina.CoMenu && x.CoPaginaPadre == Pagina.CoPagina);
                Pagina.PaginaFlotanteCol =
                    PaginaFlotanteCol.FindAll(x => x.CoMenu == Pagina.CoMenu && x.CoPaginaPadre == Pagina.CoPagina);
                Pagina.ServicioWebCol =
                    ServicioWebCol.FindAll(x => x.CoMenu == Pagina.CoMenu && x.CoPaginaPadre == Pagina.CoPagina);
                foreach (var SubPagina in Pagina.SubPaginaCol.AsNotNull())
                {
                    SubPagina.PaginaFlotanteCol = PaginaFlotanteCol.FindAll(x =>
                        x.CoMenu == SubPagina.CoMenu && x.CoPaginaPadre == SubPagina.CoPagina);
                    SubPagina.ServicioWebCol = ServicioWebCol.FindAll(x =>
                        x.CoMenu == SubPagina.CoMenu && x.CoPaginaPadre == SubPagina.CoPagina);
                }
            }
        }

        return MenuCol;
    }

    public IEnumerable<MenuModel> GetAllActivo(MenuModel c) => data.GetAllActivo(c);
    public MenuModel GetById(MenuModel c) => data.GetById(c);
}