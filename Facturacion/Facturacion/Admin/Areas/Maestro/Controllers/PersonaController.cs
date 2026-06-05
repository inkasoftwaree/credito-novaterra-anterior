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
    public class PersonaController : BaseController
    {
        private readonly IHttpClientSeguridad _httpClientSeguridad;
        private readonly IHttpClientMaestro _httpClientMaestro;
        public PersonaController(
                IHttpClientSeguridad httpClientSeguridad
            , IHttpClientMaestro httpClientMaestro
        )
        {
            _httpClientSeguridad = httpClientSeguridad;
            _httpClientMaestro = httpClientMaestro;
        }

        public IActionResult Title(PersonaModel c)
        {
            if (c.CoEmpresa != null)
            {
                TitleModel Title = new TitleModel() { TxTitle = "Usuarios", TxDescription = "Configuración de credenciales y roles" };
                Title.Id = "Persona";
                Title.BreadCrumbItemList = new();
                Title.BreadCrumbItemList.Add(new BreadCrumbItemModel() { Id = "CoEmpresa", TxTitle = c.NoEmpresa, TxValue = c.CoEmpresa.Text() });
                Title.BreadCrumbItemList.Add(new BreadCrumbItemModel() { Id = "CoModulo", TxTitle = c.NoModulo, TxValue = c.CoModulo.Text() });
                Title.BreadCrumbItemList.Add(new BreadCrumbItemModel() { Id = "CoTipoPersona", TxTitle = c.NoTipoPersona, TxValue = c.CoTipoPersona.Text() });
                return ViewComponent("LayoutPageTitle", Title);
            }
            else
            {
                return new EmptyResult();
            }
        }

        public async Task<IActionResult> IndexAdmin(PersonaModel c)
        {
            ViewBag.Rol = "Admin";
            ViewBag.TipoDocumentoLst = new SelectList(await _httpClientMaestro.GetAll(new TipoGeneralModel() { CoGrupo = EnuTipoGeneral.CoTipoDocumento }), "CoTipo", "NoTipo");
            ViewBag.EmpresaCol = await _httpClientSeguridad.Empresa_GetAll();
            return View("Index", c);
        }

        public async Task<IActionResult> IndexUser(PersonaModel c)
        {
            ViewBag.Rol = "User";
            ViewBag.TipoDocumentoLst = new SelectList(await _httpClientMaestro.GetAll(new TipoGeneralModel() { CoGrupo = EnuTipoGeneral.CoTipoDocumento }), "CoTipo", "NoTipo");
            ViewBag.EmpresaModuloCol = await _httpClientSeguridad.EmpresaModulo_GetAll(new EmpresaModuloModel() { CoEmpresa = Yo.CoEmpresa });
            return View("Index", c);
        }

        private async Task<Paging<PersonaModel>> GetAll2([FromQuery] PersonaModel c)
        {
            Paging<PersonaModel> paging = new()
            {
                items = await _httpClientMaestro.All<IEnumerable<PersonaModel>>("PersonaApi/GetAll", c),
                PageIndex = c.Filter.PageIndex,
                PageSize = c.Filter.PageSize,
                PagerId = "Persona"
            };

            foreach (PersonaModel ItemPersona in paging)
            {
                IEnumerable<TipoPersonaModel> TipoPersonaCol = await _httpClientMaestro.All<IEnumerable<TipoPersonaModel>>("TipoPersonaApi/GetAllActiveByEmpresaAndPersona", new TipoPersonaModel() { CoEmpresa = ItemPersona.CoEmpresa, CoPersona = ItemPersona.CoPersona });
                ItemPersona.TipoPersonaCol = TipoPersonaCol.ToList();
            }
            return paging;
        }

        public async Task<IActionResult> GetAllUser([FromQuery]  PersonaModel c)
        {
            if (c.Filter == null) { c.Filter = new(); }
            c.Filter.CoEmpresa = Yo.CoEmpresa;           
            return View("GetAll", await GetAll2(c));
        }

        public async Task<IActionResult> GetAllAdmin([FromQuery] PersonaModel c)
        {           
            return View("GetAll", await GetAll2(c));
        }


    }
}

