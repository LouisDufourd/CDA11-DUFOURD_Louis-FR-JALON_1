using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Mon_E_commerce.Controllers
{
    public class PanierController : Controller
    {
        [Authorize(Roles = "User")]
        public IActionResult Index()
        {
            return View();
        }

        [Authorize(Roles = "User")]
        public IActionResult Ajouter(int productId, int quantity = 1)
        {
            return RedirectToAction("Index", "Produit", productId);
        }
    }
}
