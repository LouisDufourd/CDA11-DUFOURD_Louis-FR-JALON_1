using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Mon_E_commerce.Models;
using Mon_E_commerce.ViewModels;
using Npgsql;
using System.Runtime.InteropServices;

namespace Mon_E_commerce.Controllers
{
    [AutoValidateAntiforgeryToken]
    public class PanierController : Controller
    {
        private const string ValidateMessageKey = "ValidateMessage";
        private const string ErrorMessageKey = "ErrorMessage";
        string _connectionString;

        public PanierController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("Database")!;
        }

        [Authorize(Roles = "User")]
        public IActionResult Index()
        {
            var cart = new Cart();
            try
            {
                var id = Convert.ToInt32(User.Identity!.Name);
                var cartId = GetCartId(id);
                cart = GetCart(cartId);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                Console.WriteLine(e.StackTrace);
                TempData[ErrorMessageKey] = "Erreur lors du procesus de récupération du panier.";
                return Redirect("/");
            }

            return View(cart);
        }

        [Authorize(Roles = "User")]
        public IActionResult Ajouter([FromRoute(Name = "id")] int productId, [FromQuery] int quantity = 1, string? returnUrl = null)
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
                TempData[ErrorMessageKey] = "Erreur lors du procesus de récupération des identifiant.";
                return Redirect(returnUrl);
            }

            try
            {
                CartUpdate(productId, quantity, cartId, updateProductQuery, insertProductQuery);
            }
            catch (Exception e)
            {
                TempData[ErrorMessageKey] = e.Message;
                return Redirect(returnUrl);
            }

            TempData[ValidateMessageKey] = "Le produit à bien été ajouter au panier.";
            return Redirect(returnUrl);
        }

        [Authorize(Roles = "User")]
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
                TempData[ErrorMessageKey] = "Erreur lors du procesus de récupération des identifiants.";
                return Redirect(returnUrl);
            }

            try
            {
                CartUpdate(productId, quantity, cartId, updateProductQuery);
            }
            catch (Exception e)
            {
                TempData[ErrorMessageKey] = e.Message;
                return Redirect(returnUrl);
            }

            TempData[ValidateMessageKey] = "La modification à été éfectuer avec succès";
            return Redirect(returnUrl);
        }

        [Authorize(Roles = "User")]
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
                TempData[ErrorMessageKey] = "Erreur lors du procesus de récupération des identifiant.";
                return Redirect(returnUrl);
            }

            try
            {
                CartUpdate(productId, quantity, cartId, updateProductQuery, insertProductQuery);
            }
            catch (Exception e)
            {
                TempData[ErrorMessageKey] = e.Message;
                return Redirect(returnUrl);
            }

            TempData[ValidateMessageKey] = "Le produit à bien été ajouter au panier.";
            return Redirect(returnUrl);
        }

        [Authorize(Roles = "User")]
        [HttpGet]
        public IActionResult Paiement()
        {
            return View();
        }

        [Authorize(Roles = "User")]
        [HttpPost]
        public IActionResult Paiement(PaiementViewModel viewModel)
        {
            if (!IsCorrectCardNumber(viewModel.CardNumber))
            {
                ModelState.AddModelError("CardNumber", "Le numéro de carte bancaire est invalide.");
            }
            if (!ModelState.IsValid)
            {
                return View(viewModel);
            }

            var cart = new Cart();
            try
            {
                var id = Convert.ToInt32(User.Identity!.Name);
                var cartId = GetCartId(id);
                cart = GetCart(cartId);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                Console.WriteLine(e.StackTrace);
                TempData[ErrorMessageKey] = "Erreur lors du procesus de récupération du panier.";
                return Redirect("/");
            }

            if (!IsPaiementValid())
            {
                TempData[ErrorMessageKey] = "Le paiement a échoué";
                return RedirectToAction("Index", "Panier");
            }

            try
            {
                CommandUpdate(cart);
            }
            catch (Exception e)
            {
                TempData[ErrorMessageKey] = e.Message;
                return RedirectToAction("Index", "Panier");
            }

            TempData[ValidateMessageKey] = "Le paiement a été effectué avec succès";
            return RedirectToAction("Index", "Commande");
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

            using (var connection = new NpgsqlConnection(_connectionString))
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

        private bool IsCorrectCardNumber(string cardNumber)
        {
            cardNumber = cardNumber.Replace(" ", "");
            if (!long.TryParse(cardNumber, out _))
            {
                return false;
            }

            var sum = 0;
            var doesDouble = false;
            for (int i = cardNumber.Length - 2; i >= 0; i--)
            {
                var digit = cardNumber[i];

                if (doesDouble)
                {
                    var number = (int)(2 * char.GetNumericValue(digit));
                    if (number > 9)
                    {
                        number -= 9;
                    }
                    sum += number;
                }
                else
                {
                    sum += (int)char.GetNumericValue(digit);
                }

                doesDouble = !doesDouble;
            }

            sum += (int)char.GetNumericValue(cardNumber[cardNumber.Length - 1]);

            return sum % 10 == 0;
        }

        private void CartUpdate(int productId, int quantity, int cartId, string updateProductQuery, string? insertProductQuery = null)
        {
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                using (var tran = connection.BeginTransaction())
                {
                    var rowModified = connection.Execute(updateProductQuery, new { quantity, productId, cartId }, tran);
                    try
                    {
                        if (rowModified == 0 && insertProductQuery != null)
                        {
                            rowModified = connection.Execute(insertProductQuery, new { productId, cartId, quantity }, tran);
                        }
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine(e.Message);
                        Console.WriteLine(e.StackTrace);
                        tran.Rollback();
                        throw new Exception("Erreur lors du processus d'ajout de produit.");
                    }

                    if (rowModified != 1)
                    {
                        tran.Rollback();
                        throw new Exception("Erreur lors du processus d'ajout de produit.");
                    }

                    tran.Commit();
                }
            }
        }

        private void CommandUpdate(Cart cart)
        {
            // le chiffre 2 correspond au status payé
            int orderStatusId = 2;
            int userId = Convert.ToInt32(User.Identity!.Name);

            string insertCommandQuery = """
                insert into orders 
                (order_status_id_fk, user_id_fk)
                values (@orderStatusId, @userId)
                returning order_id;
                """;
            string insertCommandProductQuery = """
                insert into orders_products
                (order_id_fk, product_id_fk, quantity, price)
                values (@order_id_fk, @product_id_fk, @quantity, @price)
                """;
            string deleteCartQuery = """
                delete from carts_products where cart_id_fk = @Cart_id
                """;

            using (var connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                using (var tran = connection.BeginTransaction())
                {
                    try
                    {
                        var orderId = connection.ExecuteScalar<int>(insertCommandQuery, new { orderStatusId, userId }, tran);

                        var orderProducts = cart.Products.Select(
                            (keyValue) => 
                            new { 
                                order_id_fk = orderId, 
                                product_id_fk = keyValue.Key.Product_id, 
                                quantity = keyValue.Value, 
                                price = keyValue.Key.Price * (1 - (keyValue.Key.Discount / 100)) 
                            });

                        var rowUpdated = connection.Execute(insertCommandProductQuery, orderProducts, tran);
                        if (rowUpdated != orderProducts.Count())
                        {
                            throw new Exception();
                        }

                        rowUpdated = connection.Execute(deleteCartQuery, new { cart.Cart_id }, tran);
                        if (rowUpdated != cart.Products.Count())
                        {
                            throw new Exception();
                        }

                        tran.Commit();
                    }
                    catch (Exception e)
                    {
                        tran.Rollback();
                        Console.WriteLine(e.Message);
                        Console.WriteLine(e.StackTrace);
                        throw new Exception("Erreur lors du processus d'insertion de commande");
                    }
                }
            }
        }

        private Cart GetCart(int cartId)
        {
            (List<Product> products, Dictionary<int, int> quantities) = GetCartProducts(cartId);

            products = products
                    .GroupBy(p => p.Product_id)
                    .Select(g =>
                    {
                        Product groupedProduct = g.First();
                        groupedProduct.Images = g.Select(p => p.Images.Single()).ToList();
                        return groupedProduct;
                    }).ToList();

            var cart = new Cart
            {
                Cart_id = cartId,
                Products = products.ToDictionary(c => c, c => quantities[c.Product_id])
            };

            return cart;
        }

        private bool IsPaiementValid()
        {
            var random = new Random().NextDouble();
            Console.WriteLine(random);
            return random >= .2;
        }

        private Tuple<List<Product>, Dictionary<int, int>> GetCartProducts(int cartId)
        {
            string selectPanierQuery = """
                select
                    p.product_id,
                    p."name",
                    p.short_desc,
                    p.price,
                    p.discount,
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
            using (var connection = new NpgsqlConnection(_connectionString))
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

                        if (!quantities.ContainsKey(product.Product_id))
                        {
                            quantities.Add(product.Product_id, quantity);
                        }

                        return product;
                    },
                    new { cartId },
                    splitOn: "image_id,quantity"
                ).ToList();

                return new Tuple<List<Product>, Dictionary<int, int>>(products, quantities);
            }
        }
    }
}
