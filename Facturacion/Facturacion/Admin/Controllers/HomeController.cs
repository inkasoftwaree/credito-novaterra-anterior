using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Mozo.Comun.Implement.Mvc;

namespace Mozo.Maestro.Controllers
{
    public class HomeController : BaseController
    {

        [AllowAnonymous]
        public IActionResult Index()
        {
            //Yo.CoEmpresa;
            return View();
        }




    }
}
