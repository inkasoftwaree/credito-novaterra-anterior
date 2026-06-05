using Microsoft.AspNetCore.Mvc;
using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.Comun.Implement.Http;
using Mozo.Comun.Implement.Mvc;
using Mozo.Model.Control;
using Mozo.Model.Maestro;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mozo.Maestro.Areas.Maestro.Controllers
{
    [Area("Maestro")]
    public class CargoController : BaseController
    {
        private readonly IHttpClientSeguridad _httpClientSeguridad;
        private readonly IHttpClientMaestro _httpClientMaestro;
        public CargoController(
                IHttpClientSeguridad httpClientSeguridad
            , IHttpClientMaestro httpClientMaestro
        )
        {
            _httpClientSeguridad = httpClientSeguridad;
            _httpClientMaestro = httpClientMaestro;
        }

        public IActionResult Title(AreaModel c)
        {
            TitleModel Title = new TitleModel() { TxTitle = "Cargos", TxDescription = "Mantenimientos de cargos" };
            if (c.CoEntidad != null)
            {
                Title.Id = "Cargo";
                Title.BreadCrumbItemList = new();
                Title.BreadCrumbItemList.Add(new BreadCrumbItemModel() { Id = "CoEntidad", TxTitle = c.NoEntidad, TxValue = c.CoEntidad.Text() });
                return ViewComponent("LayoutPageTitle", Title);
            }
            else
            {
                return new EmptyResult();
            }
        }

        public async Task<IActionResult> Index(CargoModel c)
        {
            PersonaModel Persona = new()
            {
                CoEmpresa = Yo.CoEmpresa,
                CoTipoPersona = EnuTipoGeneral.TipoPersona.Maestro.Entidad.CoTipoPersona
            };

            ViewBag.EntidadLst = await _httpClientMaestro.Persona_GetAll(Persona, c.CoEntidad.Text());
            return View(c);
        }



        public async Task<IActionResult> GetAll(CargoModel c)
        {
            c.PageSize = 30;
            c.CoEmpresa = Yo.CoEmpresa;
            Paging<CargoModel> paging = new()
            {
                items = await _httpClientMaestro.All<IEnumerable<CargoModel>>("Maestro/CargoApi/GetAll", c),
                PageIndex = c.PageIndex,
                PageSize = c.PageSize,
                PagerId = "Cargo"
            };
            return PartialView("GetAll", paging);
        }

    }
}
