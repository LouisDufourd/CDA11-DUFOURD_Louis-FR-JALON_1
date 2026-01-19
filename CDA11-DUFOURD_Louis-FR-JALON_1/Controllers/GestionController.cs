using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Mon_E_commerce.Models;
using Npgsql;

namespace Mon_E_commerce.Controllers
{
    public class GestionController : Controller
    {

        private readonly ILogger<HomeController> _logger;
        private readonly string _connectionString;

        public GestionController(ILogger<HomeController> logger, IConfiguration configuration)
        {
            _logger = logger;
            _connectionString = configuration.GetConnectionString("Database");

            if (_connectionString == null)
            {
                throw new ArgumentNullException("Il manque la chaine de connection 'Database' dans 'appsettings.json'");
            }
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Utilisateurs()
        {
            string query = """
                select 
                    u.user_id,
                    u.name,
                    u.firstname,
                    u.email,
                    u.created_at,
                    u.admin,
                    u.email_verified,
                    a.street_number,
                    a.street_name,
                    a.city,
                    a.postcode,
                    a.country
                from users u
                join addresses a on a.address_id = u.address_id_fk;
                """;

            List<User> users;

            using (var connection = new NpgsqlConnection(_connectionString))
            {
                users = connection.Query<User, Address, User>(query, (user, address) =>
                {
                    if (address != null)
                    {
                        user.Address = address;
                    }

                    return user;
                },
                splitOn: "street_number").ToList();
            }

            return View(users);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Produits()
        {
            string selectProductsQuery = """
                select 
                    product_id,
                    name,
                    price,
                    discount,
                    quantity,
                    seller,
                    sells_score,
                    created_at
                from products
                """;

            List<Product> products;
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                products = connection.Query<Product>(selectProductsQuery).ToList();
            }

            return View(products);
        }
    }
}
