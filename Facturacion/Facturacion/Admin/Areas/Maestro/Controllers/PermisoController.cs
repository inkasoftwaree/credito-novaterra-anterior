using Microsoft.AspNetCore.Mvc;
using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Implement.Http;
using Mozo.Comun.Implement.Mvc;
using Mozo.Model.Maestro;
using Mozo.Model.Seguridad;
using System.Threading.Tasks;

namespace Mozo.Maestro.Areas.Maestro.Controllers
{
    [Area("Maestro")]
    public class PermisoController : BaseController
    {
        private readonly IHttpClientSeguridad _httpClientSeguridad;

        public PermisoController(
                IHttpClientSeguridad httpClientSeguridad

        )
        {
            _httpClientSeguridad = httpClientSeguridad;

        }


        public async Task<IActionResult> GetById(PermisoModel c)
        {

          PersonaModel Persona = await _httpClientSeguridad.One<PersonaModel>("PermisoApi/GetById", c);
            if (Persona.Permiso == null) { Persona.CoEstadoPagina = EnuCommon.CoEstadoPagina.Nuevo; }

            //PersonaModel Persona = await Async<PersonaModel>("Maestro/PersonaApi/GetById", new PersonaModel() { CoEmpresa = c.CoEmpresa, CoPersona = c.CoPersona });
            //if (Persona != null)
            //{
            //    c.NoPersona = Persona.NoPersona;
            //    c.NoApellidoP = Persona.NoApellidoP;
            //    c.NoApellidoM = Persona.NoApellidoM;
            //}


            //c.CoTabPermiso = EnuSeguridad.CoTabPermiso.Permiso;
            return PartialView(Persona);
        }


        //public async Task<IActionResult> Index(PermisoModel c)
        //{
        //    ViewBag.EmpresaCol = await _httpConnect.Empresa_GetAllActivo();
        //    return View(c);
        //}


        //public IActionResult IndexUsuario(PermisoModel c)
        //{           
        //    return View(c);
        //}



    }
}