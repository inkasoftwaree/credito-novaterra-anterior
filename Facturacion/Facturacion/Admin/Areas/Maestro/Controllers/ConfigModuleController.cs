using Microsoft.AspNetCore.Mvc;
using Mozo.Comun.Helper.Global;
using Mozo.Comun.Implement.Http;
using Mozo.Comun.Implement.Mvc;
using Mozo.Model.ConfigModule;
using Mozo.Model.Empresa;
using Mozo.Model.Seguridad;
using System.Threading.Tasks;

namespace Mozo.Maestro.Areas.Maestro.Controllers
{
    [Area("Maestro")]
    public class ConfigModuleController : BaseController
    {        
        private readonly IHttpClientEmpresa _httpClientEmpresa;
        private readonly IHttpClientSeguridad _httpClientSeguridad;
        public ConfigModuleController(     
             IHttpClientEmpresa httpClientEmpresa
            , IHttpClientSeguridad httpClientSeguridad
        )
        {     
            _httpClientEmpresa = httpClientEmpresa;
            _httpClientSeguridad = httpClientSeguridad;
        }
  

        public async Task<IActionResult> FacturacionGetById(ModuloUsuarioModel c)
        {
            ModuloUsuarioModel ModuloUsuario = await _httpClientSeguridad.One<ModuloUsuarioModel>("ModuloUsuarioApi/GetById", c);
            FacturacionConfigModel FacturacionConfig = new();
            if (ModuloUsuario.TxConfiguracion.NoNulo())
            {
                FacturacionConfig = ModuloUsuario.TxConfiguracion.Deserializa<FacturacionConfigModel>();
            }
            ViewBag.LocalList = await _httpClientEmpresa.Local_GetAll(new LocalModel() { CoEmpresa = Yo.CoEmpresa }, FacturacionConfig.CoLocal.Text());
            (ModuloUsuarioModel, FacturacionConfigModel) Modelo = (c, FacturacionConfig);
            return PartialView(Modelo);
        }

        public async Task<IActionResult> SoporteGetById(ModuloUsuarioModel c)// falta terminar
        {
            c = await _httpClientSeguridad.One<ModuloUsuarioModel>("ModuloUsuarioApi/GetById", c);
            if (c.TxConfiguracion.NoNulo())
            {
                c = c.TxConfiguracion.Deserializa<ModuloUsuarioModel>();
            }
            return PartialView(c);

        }

    }
}
