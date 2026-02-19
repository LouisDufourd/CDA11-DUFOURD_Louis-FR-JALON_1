using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Mon_E_commerce.Comparers;
using Mon_E_commerce.Models;
using Mon_E_commerce.ViewModels;
using Npgsql;

namespace Mon_E_commerce.Controllers
{
    [AutoValidateAntiforgeryToken]
    public class ProduitController : Controller
    {
        private const string ValidateMessageKey = "ValidateMessage";
        private const string ErrorMessageKey = "ErrorMessage";
        private string[] _permittedExtension = { ".jpeg", ".jpg", ".png", ".gif" };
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
                    new { id },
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

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult Modifier(int id)
        {
            var viewModel = new ProductEditorViewModel("Modifier");
            string selectProductQuerry = """
                select
                    p.name,
                    seller,
                    short_desc,
                    p.description,
                    discount,
                    price,
                    sells_score,
                    quantity,
                    category_id,
                    c.name
                from products p
                left join products_categories pc on pc.product_id_fk = p.product_id
                left join categories c on c.category_id = pc.category_id_fk
                where product_id = @id;
                """;

            Product product;
            using (var connection = new NpgsqlConnection(_connexionString))
            {
                var products = connection.Query<Product, Category, Product>(selectProductQuerry, (product, category) =>
                {
                    if(category != null)
                    {
                        product.Categories.Add(category);
                    }

                    product.Product_id = id;
                    return product;
                }, new {id = id},
                splitOn: "category_id");

                if(products.Count() == 0)
                {
                    return RedirectToAction("Produits", "Gestion");
                }

                if(products.Count() != 1)
                {
                    product = products.GroupBy(p => p.Product_id).Select(g =>
                    {
                        Product groupedLivre = g.First();
                        groupedLivre.Categories = g.Select(p => p.Categories.SingleOrDefault()).DistinctBy((categorie) => categorie.Category_id).ToList()!;
                        return groupedLivre;
                    }).FirstOrDefault(products.First());
                }
                else
                {
                    product = products.First();
                }
            }

            viewModel.Product_id = product.Product_id;
            viewModel.Name = product.Name;
            viewModel.Seller = product.Seller;
            viewModel.Short_desc = product.Short_desc;
            viewModel.Description = product.Description;
            viewModel.Price = product.Price;
            viewModel.Discount = product.Discount;
            viewModel.Quantity = product.Quantity;
            viewModel.Sells_score = product.Sells_score;

            viewModel.SelectListItemsCategories = GetCategories()
                .Select(
                    categorie => new SelectListItem(
                        categorie.Name, 
                        categorie.Category_id.ToString(), 
                        product.Categories
                            .Select((categorie) => categorie.Category_id)
                            .Contains(categorie.Category_id)
                     )
                ).ToList();

            return View("ProductEditor", viewModel);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult Modifier(ProductEditorViewModel viewModel)
        {
            if(!ModelState.IsValid)
            {
                var categories = GetCategories();
                viewModel.SelectListItemsCategories = categories.Select((category) => new SelectListItem(category.Name, category.Category_id.ToString())).ToList();
                return View("ProductEditor", viewModel);
            }

            string deleletProductsCategoriesQuery = """
                delete from products_categories 
                where product_id_fk = @Product_id;
                """;
            string insertProductCategoriesQuery = """
                insert into products_categories 
                (product_id_fk, category_id_fk)
                values (@product_id, @category_id);
                """;
            string updateProductQuery = """
                update products 
                set 
                    name = @Name,
                    short_desc = @Short_desc,
                    description = @Description,
                    discount = @Discount,
                    price = @Price,
                    sells_score = @Sells_score,
                    quantity = @Quantity
                where product_id = @Product_id
                """;

            using (var connection = new NpgsqlConnection(_connexionString))
            {
                connection.Open();
                using (var tran = connection.BeginTransaction())
                {
                    try
                    {
                        connection.Execute(deleletProductsCategoriesQuery, viewModel, tran);
                        
                        var updatedRow = connection.Execute
                        (
                            insertProductCategoriesQuery, 
                            viewModel.Categories.Select(category => new { product_id = viewModel.Product_id, category_id = category }),
                            tran
                        );

                        if(updatedRow != viewModel.Categories.Count)
                        {
                            Console.WriteLine($"Il y a {updatedRow} de catégorie produit qui ont été mis à jour");
                            tran.Rollback();
                            TempData[ErrorMessageKey] = "Erreur lors de la modification du produit";
                            var categories = GetCategories();
                            viewModel.SelectListItemsCategories = categories.Select((category) => new SelectListItem(category.Name, category.Category_id.ToString())).ToList();
                            return View("ProductEditor", viewModel);
                        }

                        updatedRow = connection.Execute(updateProductQuery, viewModel, tran);

                        if (updatedRow != 1)
                        {
                            Console.WriteLine($"Il y a {updatedRow} de produit qui ont été mis à jour");
                            tran.Rollback();
                            TempData[ErrorMessageKey] = "Erreur lors de la modification du produit";
                            var categories = GetCategories();
                            viewModel.SelectListItemsCategories = categories.Select((category) => new SelectListItem(category.Name, category.Category_id.ToString())).ToList();
                            return View("ProductEditor", viewModel);
                        }

                        tran.Commit();
                    } catch (Exception e)
                    {
                        Console.WriteLine(e.Message);
                        Console.WriteLine(e.StackTrace);
                        tran.Rollback();
                        TempData[ErrorMessageKey] = "Erreur lors de la modification du produit";
                        var categories = GetCategories();
                        viewModel.SelectListItemsCategories = categories.Select((category) => new SelectListItem(category.Name, category.Category_id.ToString())).ToList();
                        return View("ProductEditor", viewModel);
                    }
                } 
            }

            TempData[ValidateMessageKey] = "La modification du produit est réussi";
            return RedirectToAction("Produits", "Gestion");
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult Ajouter()
        {
            var viewModel = new ProductEditorViewModel("Ajouter");
            viewModel.SelectListItemsCategories = GetCategories().Select(categorie => new SelectListItem(categorie.Name, categorie.Category_id.ToString())).ToList();

            return View("ProductEditor", viewModel);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult Ajouter(ProductEditorViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                viewModel.SelectListItemsCategories = GetCategories().Select(categorie => new SelectListItem(categorie.Name, categorie.Category_id.ToString())).ToList();
                return View("ProductEditor", viewModel);
            }

            if (viewModel.Images.Count > 0)
            {
                foreach (var image in viewModel.Images)
                {
                    var ext = Path.GetExtension(image.FileName).ToLowerInvariant();

                    if (string.IsNullOrEmpty(ext) || !_permittedExtension.Contains(ext))
                    {
                        viewModel.SelectListItemsCategories = GetCategories().Select(categorie => new SelectListItem(categorie.Name, categorie.Category_id.ToString())).ToList();
                        ModelState.AddModelError("Images", $"Ce type de fichier n'est pas accepté ({ext})");
                        return View("ProductEditor", viewModel);
                    }
                }
            }

            string selectSellerNameQuery = """
                Select 
                firstname || ' ' || upper(name) 
                from users 
                where user_id = @Id;
                """;
            string insertProductQuery = """
                insert into products (name, short_desc, description, price, discount, quantity, seller, sells_score)
                values (@Name, @Short_desc, @Description, @Price, @Discount, @Quantity, @Seller, @Sells_score) returning product_id;
                """;
            string insertImagesQuery = """
                insert into images (alt, product_id_fk, url)
                values (@Alt, @Product_id_fk, @Url)
                """;
            string insertProductsCategories = """
                insert into products_categories (category_id_fk, product_id_fk)
                values (@Category, @Product_id_fk)
                """;

            List<Image> images = [];

            foreach (var image in viewModel.Images)
            {
                var newImage = CreateImage(image);
                if (newImage == null) continue;
                images.Add(newImage);
            }

            using (var connection = new NpgsqlConnection(_connexionString))
            {
                connection.Open();
                using (var tran = connection.BeginTransaction())
                {
                    try
                    {
                        viewModel.Seller = connection.QuerySingle<string>(selectSellerNameQuery, new { Id = Convert.ToInt32(User.Identity.Name) }, tran);

                        var id = connection.ExecuteScalar<int>(insertProductQuery, viewModel, tran);

                        images.ForEach(image => image.Product_id_fk = id);

                        var rowUpdated = connection.Execute(insertImagesQuery, images, tran);

                        if (rowUpdated != images.Count())
                        {
                            viewModel.SelectListItemsCategories = GetCategories().Select(categorie => new SelectListItem(categorie.Name, categorie.Category_id.ToString())).ToList();
                            images.ForEach(DeleteImage);
                            tran.Rollback();
                            TempData[ErrorMessageKey] = "Erreur lors du processus d'insertion du nouveau produit.";
                            return View("ProductEditor", viewModel);
                        }

                        rowUpdated = connection.Execute(insertProductsCategories, viewModel.SelectListItemsCategories.Select(category => new { Category = category.Value, Product_id_fk = id }).ToList(), tran);

                        if (rowUpdated != viewModel.SelectListItemsCategories.Count())
                        {
                            viewModel.SelectListItemsCategories = GetCategories().Select(categorie => new SelectListItem(categorie.Name, categorie.Category_id.ToString())).ToList();
                            images.ForEach(DeleteImage);
                            tran.Rollback();
                            TempData[ErrorMessageKey] = "Erreur lors du processus d'insertion du nouveau produit.";
                            return View("ProductEditor", viewModel);
                        }

                        tran.Commit();
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine(e.Message);
                        Console.WriteLine(e.StackTrace);
                        viewModel.SelectListItemsCategories = GetCategories().Select(categorie => new SelectListItem(categorie.Name, categorie.Category_id.ToString())).ToList();
                        images.ForEach(DeleteImage);
                        tran.Rollback();
                        TempData[ErrorMessageKey] = "Erreur lors du processus d'insertion du nouveau produit.";
                        return View("ProductEditor", viewModel);
                    }

                }
            }

            TempData[ValidateMessageKey] = "La création du produit est réussi";
            return RedirectToAction("Produits", "Gestion");
        }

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

                        if (rowUpdated != 1)
                        {
                            TempData[ErrorMessageKey] = "Erreur lors du processus de suppréssion du produit, veuillez réessayer.";
                            tran.Rollback();
                        }

                        images.ForEach(DeleteImage);

                        TempData[ValidateMessageKey] = "Produit supprimer avec succès";

                        tran.Commit();
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine(e.Message);
                        Console.WriteLine(e.StackTrace);
                        TempData[ErrorMessageKey] = "Erreur lors du processus de suppréssion du produit, veuillez réessayer.";
                        tran.Rollback();
                    }
                }
            }

            return RedirectToAction("Produits", "Gestion");
        }

        private List<Category> GetCategories()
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

            return categories;
        }
        private Image? CreateImage(IFormFile? image)
        {

            if (image == null || image.Length < 0) return null;

            var filePath = Path
                .Combine("/images/products/", Path.GetFileNameWithoutExtension(Path.GetRandomFileName()) + Path.GetExtension(image.FileName))
                .ToString();

            if (!System.IO.File.Exists("wwwroot/images/products"))
            {
                Directory.CreateDirectory("wwwroot/images/products");
            }

            using (var stream = System.IO.File.Create("wwwroot" + filePath))
            {
                image.CopyTo(stream);
            }

            return new Image
            {
                Alt = image.Name,
                Url = filePath
            }; ;
        }

        private void DeleteImage(Image image)
        {
            if (!image.Url.StartsWith("http"))
                System.IO.File.Delete("wwwroot" + image.Url);
        }
    }
}
