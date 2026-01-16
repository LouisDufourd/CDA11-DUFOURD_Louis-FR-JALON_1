using Dapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Mon_E_commerce.Models;
using Mon_E_commerce.ViewModels;
using Npgsql;

namespace Mon_E_commerce.Controllers
{
    public class UtilisateurController : Controller
    {
        string _connexionString;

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
                    address_id,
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
            using(var connection = new NpgsqlConnection(_connexionString))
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
                splitOn: "address_id"
                ).First();
            }

            var viewModel = new UserEditorViewModel();

            viewModel.User_id = id;
            viewModel.Name = user.Name;
            viewModel.Firstname = user.Firstname;
            viewModel.Admin = user.Admin;

            viewModel.Address_id = user.Address.Address_id;
            viewModel.Street_number = user.Address.Street_number;
            viewModel.Street_name = user.Address.Street_name;
            viewModel.Postcode = user.Address.Postcode;
            viewModel.City = user.Address.City;
            viewModel.Country = user.Address.Country;


            return View("UserEditor", viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Modifier([FromForm] UserEditorViewModel viewModel)
        {
            return View();
        }

        [HttpGet]
        public ActionResult Supprimer(int id)
        {
            return View();
        }
    }
}
