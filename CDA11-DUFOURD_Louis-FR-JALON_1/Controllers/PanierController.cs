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
            return View();
        }

        [Authorize(Roles = "User")]
        public IActionResult Ajouter([FromRoute(Name = "id")] int productId, [FromQuery] int quantity = 1, [FromQuery] string? returnUrl = null)
        {
            if (returnUrl == null)
            {
                returnUrl = $"/Produit/Index/{productId}";
            }

            string insertProduct = """
                insert into carts_products
                (product_id_fk, cart_id_fk, quantity)
                values (@productId, @cartId, @quantity);
                """;
            string updateProduct = """
                update carts_products 
                set quantity += @quantity 
                where product_id_fk = @productId;
                """;

            int id = 0;
            int cartId = 0;
            try
            {
                id = Convert.ToInt32(User.Identity!.Name);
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
                CartUpdate(productId, quantity, cartId, updateProduct, insertProduct);
            } catch (Exception e)
            {
                ViewData[ValidateMessageKey] = e.Message;
                return Redirect(returnUrl);
            }

            TempData[ValidateMessageKey] = "Le produit à bien été ajouter au panier.";
            return Redirect(returnUrl);
        }

        public IActionResult Enlever(int productId, int quantity = 1)
        {
            return View();
        }

        public IActionResult Definir(int productId, int quantity)
        {
            return View();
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

        private void CartUpdate(int productId, int quantity, int cartId, string updateProductQuery, string insertProductQuery)
        {
            using (var connection = new NpgsqlConnection(_connexionString))
            {
                connection.Open();
                using (var tran = connection.BeginTransaction())
                {
                    try
                    {
                        var rowModified = connection.Execute(updateProductQuery, new { quantity, productId }, tran);
                        if (rowModified == 0)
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
