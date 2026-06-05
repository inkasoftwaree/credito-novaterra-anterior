using Microsoft.AspNetCore.Mvc;
using Mozo.Comun.Implement.Http;
using Mozo.Comun.Implement.Mvc;
using Mozo.Model.Maestro;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mozo.Maestro.Areas.Maestro.Controllers
{
    [Area("Maestro")]
    public class TipoPersonaController : BaseController
    {
        private readonly IHttpClientSeguridad _httpClientSeguridad;
        private readonly IHttpClientMaestro _httpClientMaestro;
        public TipoPersonaController(
                IHttpClientSeguridad httpClientSeguridad
            , IHttpClientMaestro httpClientMaestro
        )
        {
            _httpClientSeguridad = httpClientSeguridad;
            _httpClientMaestro = httpClientMaestro;
        }

        public async Task<IActionResult> Index(PersonaModel c)
        {
            c = await _httpClientMaestro.One<PersonaModel>("PersonaApi/GetById", c);
            return View(c);
        }
        public IActionResult IndexOne(TipoPersonaModel c)
        {
            return View(c);
        }

        //IEnumerable<TipoPersonaModel> GetAllActiveByEmpresaAndPersona(TipoPersonaModel c);
        //IEnumerable<TipoPersonaModel> GetAllActiveByModulo(TipoPersonaModel c);
        //IEnumerable<TipoPersonaModel> GetAllActiveByEmpresa(TipoPersonaModel c);
        public async Task<IActionResult> GetAll(TipoPersonaModel c)
        {
            List<TipoPersonaModel> TipoPersonaAllByEmpresa = null;

            TipoPersonaAllByEmpresa = await _httpClientMaestro.All<List<TipoPersonaModel>>("TipoPersonaApi/GetAllActiveByEmpresa", new TipoPersonaModel() { CoEmpresa = c.CoEmpresa });
            TipoPersonaAllByEmpresa.ToList().ForEach(x => x.CoPersona = c.CoPersona);

            List<TipoPersonaModel> TipoPersonaAllByEmpresaActive = await _httpClientMaestro.All<List<TipoPersonaModel>>("TipoPersonaApi/GetAllActiveByEmpresaAndPersona", new TipoPersonaModel() { CoEmpresa = c.CoEmpresa, CoPersona = c.CoPersona });

            foreach (TipoPersonaModel ItemTipoPersona in TipoPersonaAllByEmpresa)
            {
                TipoPersonaModel TipoPersona = TipoPersonaAllByEmpresaActive.Find(x => x.CoTipoPersona == ItemTipoPersona.CoTipoPersona);
                if (TipoPersona != null)
                {
                    ItemTipoPersona.CoEstReg = 1;
                }
            }

            return PartialView(TipoPersonaAllByEmpresa);

        }





    }
}