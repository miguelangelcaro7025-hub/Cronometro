
using Microsoft.AspNetCore.Mvc;

namespace Cronometro.Controllers
{
    public class CronometroController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}