using Microsoft.AspNetCore.Mvc;

namespace Mon_E_commerce.Controllers
{
    public class GestionController : Controller
    {
        public IActionResult Utilisateurs()
        {
            return View();
        }

        public IActionResult Produits()
        {
            return View();
        }
    }
}
