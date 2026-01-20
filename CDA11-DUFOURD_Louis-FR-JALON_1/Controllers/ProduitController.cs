using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Mon_E_commerce.Models;
using Mon_E_commerce.ViewModels;
using Npgsql;

namespace Mon_E_commerce.Controllers
{
    public class ProduitController : Controller
    {
        private const string ValidateMessageKey = "ValidateMessage";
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
        [HttpGet]
        public IActionResult Ajouter()
        {
            string selectCategoriesQuery = """
                select 
                    c.category_id, 
                    c."name" 
                from categories c 
                """;

            List<Category> categories;
            using (var connection = new NpgsqlConnection(_connexionString))
            {
                categories = connection.Query<Category>(selectCategoriesQuery).ToList();
            }

            var viewModel = new ProductEditorViewModel("Ajouter");
            viewModel.Categories = categories.Select(categorie => new SelectListItem(categorie.Name, categorie.Category_id.ToString())).ToList();

            return View("ProductEditor", viewModel);
        }

        /*[Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult Ajouter()
        {
            return View();
        }*/

        [Authorize(Roles = "Admin")]
        public IActionResult Supprimer(int id)
        {
            string selectImageQuery = "select url from images where product_id_fk = @id";
            string deleteProductsCategoriesQuery = "delete from products_categories where product_id_fk = @id";
            string deleteImageQuery = "delete from images where product_id_fk = @id";
            string deleteOrdersProductsQuery = "delete from orders_products where product_id_fk = @id";
            string deleteCartsProductsQuery = "delete from carts_products where product_id_fk = @id";
            string deleteProductQuery = "delete from products where product_id = @id";

            using (var connection = new NpgsqlConnection(_connexionString))
            {
                connection.Open();

                using (var tran = connection.BeginTransaction())
                {
                    var images = connection.Query<Image>(selectImageQuery, new { id }, tran).ToList();
                    try
                    {
                        connection.Execute(deleteProductsCategoriesQuery, new { id }, tran);
                        connection.Execute(deleteImageQuery, new { id }, tran);
                        connection.Execute(deleteOrdersProductsQuery, new { id }, tran);
                        connection.Execute(deleteCartsProductsQuery, new { id }, tran);
                        var rowUpdated = connection.Execute(deleteProductQuery, new { id }, tran);

                        if(rowUpdated != 1)
                        {
                            ViewData[ValidateMessageKey] = "Erreur lors du processus de suppréssion du produit, veuillez réessayer.";
                            tran.Rollback();
                        }

                        images.ForEach((image) =>
                        {
                            if (!image.Url.StartsWith("http"))
                                System.IO.File.Delete(image.Url);
                        });

                        TempData[ValidateMessageKey] = "Produit supprimer avec succès";

                        tran.Commit();
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine(e.Message);
                        Console.WriteLine(e.StackTrace);
                        ViewData[ValidateMessageKey] = "Erreur lors du processus de suppréssion du produit, veuillez réessayer.";
                        tran.Rollback();
                    }
                }
            }

            return RedirectToAction("Produits", "Gestion");
        }
    }
}
