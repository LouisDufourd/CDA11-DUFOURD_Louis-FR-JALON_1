using Microsoft.AspNetCore.Mvc.Rendering;
using Mon_E_commerce.Models;

namespace Mon_E_commerce.ViewModels
{
    public class RechercheViewModel
    {
        // Liste des catégories affichées dans un dropdown
        public List<Category> Categories { get; set; } = [];
    }
}
