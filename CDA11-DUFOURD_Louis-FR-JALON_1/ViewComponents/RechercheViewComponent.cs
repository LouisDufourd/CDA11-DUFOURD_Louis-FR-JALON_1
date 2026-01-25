using Dapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Mon_E_commerce.Models;
using Mon_E_commerce.ViewModels;
using Npgsql;

namespace Mon_E_commerce.ViewComponents
{
    public class RechercheViewComponent: ViewComponent
    {
        private readonly string _connexionString;
        public RechercheViewComponent(IConfiguration configuration)
        {
            _connexionString = configuration.GetConnectionString("Database")!;
            if (_connexionString == null)
            {
                throw new Exception("Error : Connexion string not found !");
            }
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            RechercheViewModel viewModel = new RechercheViewModel();
            viewModel.Categories = GetCategories();
            return View(viewModel);
        }

        private List<Category> GetCategories()
        {
            string query = "select category_id, name from categories";
            List<Category> categories;
            using (var connexion = new NpgsqlConnection(_connexionString))
            {
                categories = connexion.Query<Category>(query).ToList();
            }

            return categories;
        }
    }
}
