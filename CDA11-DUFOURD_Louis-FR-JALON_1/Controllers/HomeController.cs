using Dapper;
using Microsoft.AspNetCore.Mvc;
using Mon_E_commerce.Models;
using Npgsql;

namespace Mon_E_commerce.Controllers
{
    [AutoValidateAntiforgeryToken]
    public class HomeController : Controller
    {
        private readonly string _connectionString;

        public HomeController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("Database");

            if(_connectionString == null)
            {
                throw new ArgumentNullException("Il manque la chaine de connection 'Database' dans 'appsettings.json'");
            }
        }

        public IActionResult Index()
        {
            string query = """
                select 
                p.product_id, p."name", p.discount, p.price, p.short_desc, 
                i.image_id, i.alt, i.url 
                from products p 
                join images i on i.product_id_fk = p.product_id
                order by p.sells_score desc;
                """;

            List<Product> products;
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                products = connection.Query<Product, Models.Image, Product>
                (
                    query,
                    (product, image) =>
                    {
                        if (image is not null)
                        {
                            product.Images.Add(image);
                        }

                        return product;
                    },
                    splitOn: "image_id"
                ).ToList();

                products = products
                    .GroupBy(p => p.Product_id)
                    .Select(g =>
                    {
                        Product groupedProduct = g.First();
                        groupedProduct.Images = g.Select(p => p.Images.Single()).ToList();
                        return groupedProduct;
                    })
                    .ToList();

                foreach (var product in products)
                {
                    product.Images.Sort((image1, image2) => image1.Image_id - image2.Image_id);
                }
            }

            return View(products);
        }

        public IActionResult Recherche(string sens = "desc", string q = "", string ordre = "sells_score", int categorie = 0)
        {
            string query = """
                select 
                p.product_id, p."name", p.discount, p.description, p.price, p.short_desc, 
                i.image_id, i.alt, i.url,
                c.category_id, c."name"
                from products p 
                join images i on i.product_id_fk = p.product_id
                left join products_categories pc on pc.product_id_fk = p.product_id
                left join categories c on c.category_id = pc.category_id_fk
                where (
                    unaccent(lower(p."name")) like '%' || unaccent(lower(@search)) || '%' 
                    or unaccent(lower(p.short_desc)) like '%' || unaccent(lower(@search)) || '%' 
                    or unaccent(lower(p.description)) like '%' || unaccent(lower(@search)) || '%'
                )
                @category
                order by @order @direction;
                """;

            var allowedColumns = new Dictionary<string, string>
            {
                ["price"] = "p.price",
                ["name"] = "p.\"name\"",
                ["discount"] = "p.discount",
                ["sells_score"] = "p.sells_score",
                ["quantity"] = "p.quantity",
                ["creation_date"] = "p.creation_date",
            };

            var orderColumn = allowedColumns.ContainsKey(ordre) ? allowedColumns[ordre] : "p.sells_score";

            query = query.Replace("@order @direction", $"{orderColumn} {sens}");

            if(categorie != 0)
            {
                query = query.Replace("@category", "and c.category_id = @category");
            }
            else
            {
                query = query.Replace("@category", "");
            }

            Console.WriteLine(query);

            List<Product> products;
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                products = connection.Query<Product, Image, Category, Product>
                (
                    query,
                    (product, image, category) =>
                    {
                        if (image is not null)
                        {
                            product.Images.Add(image);
                        }

                        if(category is not null)
                        {
                            product.Categories.Add(category);
                        }

                        return product;
                    },
                    new { search = q, category = categorie },
                    splitOn: "product_id, image_id, category_id"
                ).ToList();

                products = products
                    .GroupBy(p => p.Product_id)
                    .Select(g =>
                    {
                        Product groupedProduct = g.First();
                        groupedProduct.Images = g.Select(p => p.Images.Single()).ToList();
                        groupedProduct.Categories = g.Select(p => p.Categories.Single()).ToList();
                        return groupedProduct;
                    })
                    .ToList();

                foreach (var product in products)
                {
                    product.Images.Sort((image1, image2) => image1.Image_id - image2.Image_id);
                }
            }

            return View("Index", products);
        }

        public IActionResult Connexion()
        {
            return View();
        }

        public IActionResult Deconnexion()
        {
            return View();
        }
    }
}
