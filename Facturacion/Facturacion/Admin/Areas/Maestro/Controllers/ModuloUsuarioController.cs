using Microsoft.AspNetCore.Mvc;
using Mozo.Comun.Helper.Global;
using Mozo.Comun.Implement.Http;
using Mozo.Comun.Implement.Mvc;
using Mozo.Model.Seguridad;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mozo.Maestro.Areas.Maestro.Controllers

{
    [Area("Maestro")]
    public class ModuloUsuarioController : BaseController
    {
        private readonly IHttpClientSeguridad _httpClientSeguridad;
        public ModuloUsuarioController(
                IHttpClientSeguridad httpClientSeguridad
        )
        {
            _httpClientSeguridad = httpClientSeguridad;
        }



        public IActionResult Index(ModuloUsuarioModel c)
        {
            return View(c);
        }

        public async Task<IActionResult> GetAll(ModuloUsuarioModel c)
        {
            IEnumerable<ModuloUsuarioModel> r = await _httpClientSeguridad.All<IEnumerable<ModuloUsuarioModel>>("ModuloUsuarioApi/GetAllPersona", c);
            return PartialView(r);
        }

        public async Task<IActionResult> GetById(ModuloUsuarioModel c)
        {
            c = await _httpClientSeguridad.One<ModuloUsuarioModel>("ModuloUsuarioApi/GetById", c);

            await _httpClientSeguridad.EmpresaModulo_GetAll(new EmpresaModuloModel() { CoEmpresa = c.CoEmpresa });

            ViewBag.EmpresaModuloCol = await _httpClientSeguridad.EmpresaModulo_GetAll(new EmpresaModuloModel() { CoEmpresa = c.CoEmpresa }, true);
            ViewBag.PerfilCol = await _httpClientSeguridad.Perfil_GetAll(new PerfilModel() { CoModulo = c.CoModulo });

            //ViewBag.EmpresaModuloCol = await _httpClientSeguridad.EmpresaModulo_GetAll(new EmpresaModuloModel() { CoEmpresa = c.CoEmpresa });
            //ViewBag.PerfilCol = await _httpClientSeguridad.Perfil_GetAll(new PerfilModel() { CoModulo = c.CoModulo });

            return PartialView(c);
        }


      



    }
}