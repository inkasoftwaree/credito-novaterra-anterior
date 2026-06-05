using Mozo.Comun.Helper.Global;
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

public class PerfilPrivilegioBusiness : IDisposable
{
    PerfilPrivilegioData data;

    public PerfilPrivilegioBusiness()
    {
        data = new PerfilPrivilegioData();
    }
    public void Dispose() => data.Dispose();

    public int Insert(PerfilPrivilegioModel c) => data.Insert(c);
    public int Delete(PerfilPrivilegioModel c) => data.Delete(c);
    public IEnumerable<MenuModel> GetAll(PerfilModel c)
    {
        MenuBusiness bMenu = new();
        List<MenuModel> MenuCol = bMenu.GetAllMenuAndPagina(new MenuModel { CoModulo = c.CoModulo, CoEstReg = 1 }).ToList();

        List<PerfilPrivilegioModel> PrivilegioPerfilCol = data.GetAll(new PerfilPrivilegioModel { CoModulo = c.CoModulo, CoPerfil = c.CoPerfil }).ToList();

        PerfilPrivilegioModel? tmp = null;

        foreach (MenuModel Menu in MenuCol.AsNotNull())
            foreach (PaginaModel Pagina in Menu.PaginalCol.AsNotNull())
            {
                tmp = PrivilegioPerfilCol.FirstOrDefault(x =>
                    x.CoModulo == Pagina.CoModulo && x.CoMenu == Pagina.CoMenu && x.CoPagina == Pagina.CoPagina);
                if (tmp != null)
                    Pagina.CoEstReg2 = true;
                else
                    Pagina.CoEstReg2 = false;

                foreach (var Flotante in Pagina.PaginaFlotanteCol.AsNotNull())
                {
                    tmp = PrivilegioPerfilCol.FirstOrDefault(x =>
                        x.CoModulo == Flotante.CoModulo && x.CoMenu == Flotante.CoMenu && x.CoPagina == Flotante.CoPagina);
                    if (tmp != null)
                        Flotante.CoEstReg2 = true;
                    else
                        Flotante.CoEstReg2 = false;
                }

                foreach (var WebService in Pagina.ServicioWebCol.AsNotNull())
                {
                    tmp = PrivilegioPerfilCol.FirstOrDefault(x =>
                        x.CoModulo == WebService.CoModulo && x.CoMenu == WebService.CoMenu &&
                        x.CoPagina == WebService.CoPagina);
                    if (tmp != null)
                        WebService.CoEstReg2 = true;
                    else
                        WebService.CoEstReg2 = false;
                }


                foreach (var SubPagina in Pagina.SubPaginaCol.AsNotNull())
                {
                    tmp = PrivilegioPerfilCol.FirstOrDefault(x =>
                        x.CoModulo == SubPagina.CoModulo && x.CoMenu == SubPagina.CoMenu &&
                        x.CoPagina == SubPagina.CoPagina);
                    if (tmp != null)
                        SubPagina.CoEstReg2 = true;
                    else
                        SubPagina.CoEstReg2 = false;


                    foreach (var Flotante in SubPagina.PaginaFlotanteCol.AsNotNull())
                    {
                        tmp = PrivilegioPerfilCol.FirstOrDefault(x =>
                            x.CoModulo == Flotante.CoModulo && x.CoMenu == Flotante.CoMenu &&
                            x.CoPagina == Flotante.CoPagina);
                        if (tmp != null)
                            Flotante.CoEstReg2 = true;
                        else
                            Flotante.CoEstReg2 = false;
                    }

                    foreach (var WebService in SubPagina.ServicioWebCol.AsNotNull())
                    {
                        tmp = PrivilegioPerfilCol.FirstOrDefault(x =>
                            x.CoModulo == WebService.CoModulo && x.CoMenu == WebService.CoMenu &&
                            x.CoPagina == WebService.CoPagina);
                        if (tmp != null)
                            WebService.CoEstReg2 = true;
                        else
                            WebService.CoEstReg2 = false;
                    }
                }
            }


        return MenuCol;
    }
}