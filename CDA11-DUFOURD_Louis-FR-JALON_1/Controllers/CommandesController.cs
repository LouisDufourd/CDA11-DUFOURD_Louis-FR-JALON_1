using Microsoft.AspNetCore.Mvc;

namespace Mon_E_commerce.Controllers
{
    public class CommandesController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
