using Dapper;
using Microsoft.AspNetCore.Mvc;
using Mon_E_commerce.Models;
using Mon_E_commerce.ViewModels;
using Npgsql;

namespace Mon_E_commerce.Controllers
{
    [AutoValidateAntiforgeryToken]
    public class UtilisateurController : Controller
    {

        private const string ValidateMessageKey = "ValidateMessage";
        private const string ErrorMessageKey = "ErrorMessage";
        private string _connexionString;

        public UtilisateurController(IConfiguration configuration)
        {
            _connexionString = configuration.GetConnectionString("Database")!;
        }

        public ActionResult Modifier(int id)
        {
            string query = """
                select 
                    name,
                    firstname,
                    admin,
                    street_number,
                    street_name,
                    city,
                    postcode,
                    country
                from users u
                join addresses a on a.address_id = u.address_id_fk
                where user_id = @id
                """;
            User user;
            using (var connection = new NpgsqlConnection(_connexionString))
            {
                user = connection.Query<User, Address, User>(query, (user, address) =>
                {
                    if (address != null)
                    {
                        user.Address = address;
                    }

                    return user;
                },
                new { id = id },
                splitOn: "street_number"
                ).First();
            }

            var viewModel = new UserEditorViewModel
            {
                User_id = id,
                Name = user.Name,
                Firstname = user.Firstname,
                Admin = user.Admin,

                Street_number = user.Address.Street_number,
                Street_name = user.Address.Street_name,
                Postcode = user.Address.Postcode,
                City = user.Address.City,
                Country = user.Address.Country
            };


            return View("UserEditor", viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Modifier([FromForm] UserEditorViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                return View("UserEditor", viewModel);
            }

            string updateAddressQuery = """
                update addresses set 
                    street_number = @Street_number, 
                    street_name = @Street_name, 
                    city = @City,
                    postcode = @Postcode, 
                    country = @Country 
                where address_id = (select address_id_fk from users where user_id = @User_id);
                """;

            string updateUserQuery = @"update users set name = @Name, firstname = @Firstname, admin = @Admin where user_id = @User_id;";

            using (var connection = new NpgsqlConnection(_connexionString))
            {
                connection.Open();
                using (var tran = connection.BeginTransaction())
                {
                    try
                    {
                        var rowUpdated = connection.Execute(updateUserQuery, viewModel, tran);

                        if (rowUpdated != 1)
                        {
                            tran.Rollback();
                            TempData[ErrorMessageKey] = "Erreur lors du processus de la modification de l'utilsateur, veuillez réessayer.";
                            return View("UserEditor", viewModel);
                        }

                        rowUpdated = connection.Execute(updateAddressQuery, viewModel, tran);

                        if (rowUpdated != 1)
                        {
                            tran.Rollback();
                            TempData[ErrorMessageKey] = "Erreur lors du processus de la modification de l'utilsateur, veuillez réessayer.";
                            return View("UserEditor", viewModel);
                        }

                        tran.Commit();
                    }
                    catch (Exception e)
                    {
                        tran.Rollback();
                        Console.WriteLine(e.Message);
                        Console.WriteLine(e.StackTrace);
                        TempData[ErrorMessageKey] = $"Erreur lors du processus de la modification de l'utilsateur, veuillez réessayer.";
                        return View("UserEditor", viewModel);
                    }
                }
            }

            TempData[ValidateMessageKey] = "L'utilisateur à été modifier avec succés";
            return RedirectToAction("Utilisateurs", "Gestion");
        }

        [HttpGet]
        public ActionResult Supprimer(int id)
        {
            string deleteOrderProductsQuery = @"delete from orders_products where order_id_fk in (select order_id from orders where user_id_fk = @id);";
            string deleteCartProductsQuery = @"delete from carts_products where cart_id_fk in (select cart_id from carts where user_id_fk = @id);";
            string deleteOrderQuery = @"delete from orders where user_id_fk = @id;";
            string deleteCartQuery = @"delete from carts where user_id_fk = @id;";
            string selectAddressIdQuerry = @"select address_id_fk from users where user_id = @id";
            string deleteUserQuery = @"delete from users where user_id = @id";
            string deleteAddresseQuerry = @"delete from addresses where address_id = @addressId";

            using (var connection = new NpgsqlConnection(_connexionString))
            {
                connection.Open();
                using (var tran = connection.BeginTransaction())
                {
                    try
                    {
                        var addressId = connection.QuerySingle<int>(selectAddressIdQuerry, new { id = id }, tran);

                        connection.Execute(deleteOrderProductsQuery, new { id = id });
                        connection.Execute(deleteCartProductsQuery, new { id = id });
                        connection.Execute(deleteOrderQuery, new { id = id });
                        connection.Execute(deleteCartQuery, new { id = id });
                        
                        var rowUpdated = connection.Execute(deleteUserQuery, new { id = id });

                        if(rowUpdated != 1)
                        {
                            tran.Rollback();
                            TempData[ErrorMessageKey] = $"Erreur lors du processus de la suppression de l'utilsateur, veuillez réessayer.";
                            return RedirectToAction("Utilisateurs", "Gestion");
                        }

                        rowUpdated = connection.Execute(deleteAddresseQuerry, new { addressId = addressId });

                        if (rowUpdated != 1)
                        {
                            tran.Rollback();
                            TempData[ErrorMessageKey] = $"Erreur lors du processus de la suppression de l'utilsateur, veuillez réessayer.";
                            return RedirectToAction("Utilisateurs", "Gestion");
                        }

                        tran.Commit();

                        TempData[ValidateMessageKey] = $"Suppression de l'utilisateur réussi";
                        return RedirectToAction("Utilisateurs", "Gestion");
                    }
                    catch (Exception e)
                    {
                        tran.Rollback();
                        Console.WriteLine(e.Message);
                        Console.WriteLine(e.StackTrace);
                        TempData[ErrorMessageKey] = $"Erreur lors du processus de la suppression de l'utilsateur, veuillez réessayer.";
                        return RedirectToAction("Utilisateurs", "Gestion");
                    }
                }
            }
        }
    }
}
