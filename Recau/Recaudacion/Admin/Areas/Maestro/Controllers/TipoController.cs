using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.Comun.Implement.Http;
using Mozo.Comun.Implement.Mvc;
using Mozo.Model.Control;
using Mozo.Model.Maestro;
using Mozo.Model.Seguridad;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mozo.Maestro.Areas.Maestro.Controllers
{

    [Area("Maestro")]
    public class TipoController : BaseController
    {

        private readonly IHttpClientSeguridad _httpClientSeguridad;
        private readonly IHttpClientMaestro _httpClientMaestro;
        public TipoController(
                IHttpClientSeguridad httpClientSeguridad
            , IHttpClientMaestro httpClientMaestro
        )
        {
            _httpClientSeguridad = httpClientSeguridad;
            _httpClientMaestro = httpClientMaestro;
        }

        public IActionResult Title(TipoModel c)
        {
            TitleModel Title = new TitleModel() { TxTitle = "Tipos", TxDescription = "Tablas maestras" };
            if (c.CoGrupo != null)
            {
                Title.Id = "Tipo";
                Title.BreadCrumbItemList = new();
                Title.BreadCrumbItemList.Add(new BreadCrumbItemModel() { Id = "CoEmpresa", TxTitle = c.NoEmpresa, TxValue = c.CoEmpresa.Text() });
                Title.BreadCrumbItemList.Add(new BreadCrumbItemModel() { Id = "CoModulo", TxTitle = c.NoModulo, TxValue = c.CoModulo.Text() });
                Title.BreadCrumbItemList.Add(new BreadCrumbItemModel() { Id = "CoGrupo", TxTitle = c.NoGrupo, TxValue = c.CoGrupo.Text() });
                return ViewComponent("LayoutPageTitle", Title);
            }
            else
            {
                return new EmptyResult();
            }
        }

        public async Task<IActionResult> IndexAdmin(TipoModel c)
        {
            ViewBag.Rol = "Admin";          
            ViewBag.EmpresaList = await _httpClientSeguridad.Empresa_GetAll();
            return View("Index", c);
        }

        public async Task<IActionResult> IndexUser(TipoModel c)
        {
            ViewBag.Rol = "User";            
            ViewBag.EmpresaModuloList = await _httpClientSeguridad.EmpresaModulo_GetAll(new EmpresaModuloModel() { CoEmpresa = Yo.CoEmpresa });
            return View("Index", c);
        }

        public async Task<IActionResult> GetAllUser([FromQuery] TipoModel c)
        {
            c.CoEmpresa = Yo.CoEmpresa;
            return View("GetAll", await GetAll2(c));
            //return RedirectToAction("GetAllAdmin", c);
        }

        public async Task<IActionResult> GetAllAdmin([FromQuery] TipoModel c)
        {
            //Paging<TipoModel> paging = new()
            //{
            //    items = await _httpClientMaestro.All<IEnumerable<TipoModel>>("TipoApi/GetAll", c),
            //    PageIndex = c.Filter.PageIndex,
            //    PageSize = c.Filter.PageSize,
            //    PagerId = "Tipo"
            //};

            return View("GetAll", await GetAll2(c));
            //string viewHtml = this.RenderViewAsync("GetAll", await GetAll2(c));
            //return Json(new { entity = c, view = viewHtml, success = true });
        }


        private async Task<Paging<TipoModel>> GetAll2([FromQuery] TipoModel c)
        {
            Paging<TipoModel> paging = new()
            {
                items = await _httpClientMaestro.All<IEnumerable<TipoModel>>("TipoApi/GetAll", c),
                PageIndex = c.Filter.PageIndex,
                PageSize = c.Filter.PageSize,
                PagerId = "Tipo"
            };
            return paging;
        }



    }
}