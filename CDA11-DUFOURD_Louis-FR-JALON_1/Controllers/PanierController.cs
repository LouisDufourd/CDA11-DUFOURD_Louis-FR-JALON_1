using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Mon_E_commerce.Models;
using Npgsql;
using System.Reflection.Metadata;
using System.Xml;

namespace Mon_E_commerce.Controllers
{
    public class PanierController : Controller
    {

        private const string ValidateMessageKey = "ValidateMessage";
        string _connexionString;

        public PanierController(IConfiguration configuration)
        {
            _connexionString = configuration.GetConnectionString("Database")!;
        }

        [Authorize(Roles = "User")]
        public IActionResult Index()
        {
            int cartId = 0;
            try
            {
                var id = Convert.ToInt32(User.Identity!.Name);
                cartId = GetCartId(id);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                Console.WriteLine(e.StackTrace);
                ViewData[ValidateMessageKey] = "Erreur lors du procesus de récupération des identifiant.";
                return Redirect("/");
            }

            string selectPanierQuery = """
                select
                    p.product_id,
                    p."name",
                    p.short_desc,
                    i.image_id,
                    i.url,
                    cp.quantity
                from carts_products cp
                join products p on p.product_id = cp.product_id_fk
                join images i on i.product_id_fk = p.product_id
                where cp.cart_id_fk = @cartId;
                """;

            List<Product> products;
            Dictionary<int, int> quantities = [];
            using (var connection = new NpgsqlConnection(_connexionString))
            {
                products = connection.Query<Product, Image, int, Product>
                (
                    selectPanierQuery,
                    (product, image, quantity) =>
                    {
                        if (image != null) 
                        {
                            product.Images.Add(image);
                        }

                        if(!quantities.ContainsKey(product.Product_id))
                        {
                            quantities.Add(product.Product_id, quantity);
                        }

                        return product;
                    },
                    new { cartId },
                    splitOn: "image_id,quantity"
                ).ToList();
            }

            products = products
                    .GroupBy(p => p.Product_id)
                    .Select(g =>
                    {
                        Product groupedProduct = g.First();
                        groupedProduct.Images = g.Select(p => p.Images.Single()).ToList();
                        return groupedProduct;
                    }).ToList();

            var cart = new Cart();

            cart.Cart_id = cartId;
            cart.Products = products.ToDictionary(c => c, c => quantities[c.Product_id]);

            return View(cart);
        }

        [Authorize(Roles = "User")]
        public IActionResult Ajouter([FromRoute(Name = "id")] int productId, [FromQuery] int quantity = 1, [FromQuery] string? returnUrl = null)
        {
            if (returnUrl == null)
            {
                returnUrl = $"/Produit/Index/{productId}";
            }

            string insertProductQuery = """
                insert into carts_products
                (product_id_fk, cart_id_fk, quantity)
                values (@productId, @cartId, @quantity);
                """;
            string updateProductQuery = """
                update carts_products 
                set quantity = quantity + @quantity 
                where 
                    product_id_fk = @productId
                    and cart_id_fk = @cartId
                ;
                """;

            int cartId = 0;
            try
            {
                var id = Convert.ToInt32(User.Identity!.Name);
                cartId = GetCartId(id);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                Console.WriteLine(e.StackTrace);
                ViewData[ValidateMessageKey] = "Erreur lors du procesus de récupération des identifiant.";
                return Redirect(returnUrl);
            }

            try
            {
                CartUpdate(productId, quantity, cartId, updateProductQuery, insertProductQuery);
            }
            catch (Exception e)
            {
                ViewData[ValidateMessageKey] = e.Message;
                return Redirect(returnUrl);
            }

            TempData[ValidateMessageKey] = "Le produit à bien été ajouter au panier.";
            return Redirect(returnUrl);
        }

        public IActionResult Enlever([FromRoute(Name = "id")] int productId, [FromQuery] int quantity = 1, [FromQuery] string? returnUrl = null)
        {
            if (returnUrl == null)
            {
                returnUrl = $"/Produit/Index/{productId}";
            }

            string updateProductQuery = """
                update carts_products 
                set quantity = quantity - @quantity 
                where 
                    product_id_fk = @productId
                    and cart_id_fk = @cartId
                ;
                """;

            int cartId = 0;
            try
            {
                var id = Convert.ToInt32(User.Identity!.Name);
                cartId = GetCartId(id);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                Console.WriteLine(e.StackTrace);
                ViewData[ValidateMessageKey] = "Erreur lors du procesus de récupération des identifiants.";
                return Redirect(returnUrl);
            }

            try
            {
                CartUpdate(productId, quantity, cartId, updateProductQuery);
            }
            catch (Exception e)
            {
                ViewData[ValidateMessageKey] = e.Message;
                return Redirect(returnUrl);
            }

            TempData[ValidateMessageKey] = "La modification à été éfectuer avec succès";
            return Redirect(returnUrl);
        }

        public IActionResult Definir([FromRoute(Name = "id")] int productId, [FromQuery] int quantity, [FromQuery] string? returnUrl = null)
        {
            if (returnUrl == null)
            {
                returnUrl = $"/Produit/Index/{productId}";
            }

            string insertProductQuery = """
                insert into carts_products
                (product_id_fk, cart_id_fk, quantity)
                values (@productId, @cartId, @quantity);
                """;
            string updateProductQuery = """
                update carts_products 
                set quantity = @quantity 
                where 
                    product_id_fk = @productId
                    and cart_id_fk = @cartId
                ;
                """;

            int cartId = 0;
            try
            {
                var id = Convert.ToInt32(User.Identity!.Name);
                cartId = GetCartId(id);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                Console.WriteLine(e.StackTrace);
                ViewData[ValidateMessageKey] = "Erreur lors du procesus de récupération des identifiant.";
                return Redirect(returnUrl);
            }

            try
            {
                CartUpdate(productId, quantity, cartId, updateProductQuery, insertProductQuery);
            }
            catch (Exception e)
            {
                ViewData[ValidateMessageKey] = e.Message;
                return Redirect(returnUrl);
            }

            TempData[ValidateMessageKey] = "Le produit à bien été ajouter au panier.";
            return Redirect(returnUrl);
        }

        [Authorize(Roles = "User")]
        public IActionResult Paiement()
        {
            return View();
        }


        private int GetCartId(int userId)
        {
            string selectCartIdQuery = """
                select cart_id from carts where user_id_fk = @id
                """;
            string insertCart = """
                insert into carts (user_id_fk)
                values (@id) returning cart_id;
                """;

            using (var connection = new NpgsqlConnection(_connexionString))
            {
                connection.Open();

                int cartId = 0;

                using (var tran = connection.BeginTransaction())
                {
                    try
                    {
                        cartId = connection.QuerySingle<int>(selectCartIdQuery, new { id = userId }, tran);
                    }
                    catch (InvalidOperationException e) when (e.Message.Contains("Sequence contains no elements", StringComparison.OrdinalIgnoreCase))
                    {
                        try
                        {
                            cartId = connection.ExecuteScalar<int>(insertCart, new { id = userId }, tran);
                            tran.Commit();
                        }
                        catch (Exception ex)
                        {
                            tran.Rollback();
                            throw ex;
                        }
                    }
                    catch (Exception e)
                    {
                        tran.Rollback();
                        throw e;
                    }
                }

                if (cartId == 0) throw new Exception("Erreur lors de la récupération de l'id.");

                return cartId;
            }
        }

        private void CartUpdate(int productId, int quantity, int cartId, string updateProductQuery, string? insertProductQuery = null)
        {
            using (var connection = new NpgsqlConnection(_connexionString))
            {
                connection.Open();
                using (var tran = connection.BeginTransaction())
                {
                    try
                    {
                        var rowModified = connection.Execute(updateProductQuery, new { quantity, productId, cartId }, tran);
                        if (rowModified == 0 && insertProductQuery != null)
                        {
                            rowModified = connection.Execute(insertProductQuery, new { productId, cartId, quantity }, tran);
                        }

                        if (rowModified != 1)
                        {
                            tran.Rollback();
                            throw new Exception("Erreur lors du processus d'ajout de produit.");
                        }

                        tran.Commit();
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine(e.Message);
                        Console.WriteLine(e.StackTrace);
                        tran.Rollback();
                        throw new Exception("Erreur lors du processus d'ajout de produit.");
                    }
                }
            }
        }
    }
}
