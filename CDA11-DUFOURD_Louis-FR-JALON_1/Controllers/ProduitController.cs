using Microsoft.AspNetCore.Mvc;

namespace Mon_E_commerce.Controllers
{
    public class ProduitController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Modifier(int id)
        {
            return View();
        }

        public IActionResult Ajouter()
        {
            return View();
        }
    }
}
