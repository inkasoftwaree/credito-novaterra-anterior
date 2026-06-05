using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Mozo.Comun.Helper.Global;
using Mozo.Comun.Implement.Http;
using Mozo.Comun.Implement.Mvc;
using Mozo.Model;
using Mozo.Model.Control;
using Mozo.Model.Maestro;
using Mozo.Model.Seguridad;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mozo.Maestro.Areas.Maestro.Controllers
{
    [Area("Maestro")]
    public class ParametroController : BaseController
    {
        private readonly IHttpClientSeguridad _httpClientSeguridad;
        private readonly IHttpClientMaestro _httpClientMaestro;

        private ConfigurationModel config;
        public ParametroController(
                IHttpClientSeguridad httpClientSeguridad
            , IHttpClientMaestro httpClientMaestro
            , IConfiguration configuration
        )
        {
            _httpClientSeguridad = httpClientSeguridad;
            _httpClientMaestro = httpClientMaestro;

            config = new ConfigurationModel();
            configuration.Bind(config);//services.AddSingleton(config);

        }


        public IActionResult Title(ParametroModel c)
        {
            TitleModel Title = new TitleModel() { TxTitle = "Parametros", TxDescription = "Configuración de parametros" };
            if (c.CoEmpresa != null)
            {
                Title.Id = "Parametro";
                Title.BreadCrumbItemList = new();
                Title.BreadCrumbItemList.Add(new() { Id = "CoEmpresa", TxTitle = c.NoEmpresa, TxValue = c.CoEmpresa.Text() });
                Title.BreadCrumbItemList.Add(new() { Id = "CoModulo", TxTitle = c.NoModulo, TxValue = c.CoModulo.Text() });
                return ViewComponent("LayoutPageTitle", Title);
            }
            else
            {
                return new EmptyResult();
            }

        }

        public async Task<IActionResult> IndexAdmin(ParametroModel c)
        {
            ViewBag.Rol = "Admin";
            ViewBag.EmpresaCol = await _httpClientSeguridad.Empresa_GetAll();
            return View("Index", c);
        }

        public async Task<IActionResult> IndexUser(ParametroModel c)
        {
            ViewBag.Rol = "User";
            ViewBag.EmpresaModuloLst = await _httpClientSeguridad.EmpresaModulo_GetAll(new EmpresaModuloModel() { CoEmpresa = Yo.CoEmpresa });
            return View("Index", c);
        }

        public IActionResult GetAllUser(ParametroModel c)
        {
            //c.CoModulo = config.CoModulo;
            c.CoEmpresa = Yo.CoEmpresa;
            return RedirectToAction("GetAllAdmin", c);
        }

        public async Task<IActionResult> GetAllAdmin(ParametroModel c)
        {
            IEnumerable<ParametroModel> r = await _httpClientMaestro.All<IEnumerable<ParametroModel>>("ParametroApi/GetAll", c);
            return PartialView("GetAll", r);
        }

        public async Task<IActionResult> GetById(ParametroModel c)
        {
            c = await _httpClientMaestro.One<ParametroModel>("ParametroApi/GetById", c);
            return PartialView(c);

        }

    }
}