using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Mon_E_commerce.Models;
using Mon_E_commerce.ViewModels;
using Npgsql;

namespace Mon_E_commerce.Controllers
{
    public class ProduitController : Controller
    {
        string _connexionString;

        public ProduitController(IConfiguration configuration)
        {
            _connexionString = configuration.GetConnectionString("Database")!;
        }

        public IActionResult Index(int id)
        {
            string query = """
                select product_id, description, discount, name, price, seller, quantity, image_id, alt, url
                from products p
                join images i on p.product_id = i.product_id_fk
                where p.product_id = @id
                """;
            Product product = new Product();
            
            using (var connexion = new NpgsqlConnection(_connexionString))
            {
                var products = connexion.Query<Product, Image, Product>(
                    query,
                    (product, image) =>
                    {
                        if (image is not null)
                        {
                            product.Images.Add(image);
                        }

                        return product;
                    },
                    new { id = id },
                    splitOn: "image_id"
                ).ToList();

                product = products
                    .GroupBy(p => p.Product_id)
                    .Select(g =>
                    {
                        Product groupedProduct = g.First();
                        groupedProduct.Images = g.Select(p => p.Images.Single()).ToList();
                        return groupedProduct;
                    })
                    .First();
            }

            var viewModel = new ProduitViewModel();

            viewModel.Product = product;
            var res = product.Price * (1 - (product.Discount / 100));
            viewModel.ReducedPrice = Math.Round(res, 2);

            return View(viewModel);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Modifier(int id)
        {
            return View();
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Ajouter()
        {
            return View();
        }
    }
}
