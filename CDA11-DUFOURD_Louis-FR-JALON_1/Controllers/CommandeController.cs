using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Mon_E_commerce.Models;
using Mon_E_commerce.ViewModels;
using Npgsql;

namespace Mon_E_commerce.Controllers
{
    [AutoValidateAntiforgeryToken]
    public class CommandeController : Controller
    {
        private const string ValidateMessageKey = "ValidateMessage";
        private const string ErrorMessageKey = "ErrorMessage";
        string _connectionString;

        public CommandeController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("Database")!;
        }

        [Authorize(Roles = "User")]
        public IActionResult Index()
        {
            var userId = Convert.ToInt32(User.Identity!.Name);

            var viewModel = GetViewModels(userId);

            return View(viewModel);
        }

        [Authorize(Roles = "User")]
        public IActionResult Detail(int id)
        {
            var userId = Convert.ToInt32(User.Identity!.Name);
            var order = GetOrder(id);

            if(order.User_id_fk != userId)
            {
                return Forbid();
            }

            return View(order);
        }

        [Authorize(Roles = "User")]
        public IActionResult Supprimer(int id)
        {
            var userId = Convert.ToInt32(User.Identity!.Name);

            if (GetOrderUserId(id) != userId)
            {
                return Forbid();
            }

            try
            {
                DeleteOrder(id);
            } catch (Exception e)
            {
                TempData[ErrorMessageKey] = e.Message;
                return RedirectToAction("Index", "Commande");
            }

            TempData[ValidateMessageKey] = "Suppression de la commande effectuer avec succès.";
            return RedirectToAction("Index", "Commande");
        }

        private void DeleteOrder(int id)
        {
            string deleteOrdersProducts = "delete from orders_products where order_id_fk = @id";
            string deleteOrder = "delete from order where order_id = @id";

            using (var connection = new NpgsqlConnection(_connectionString)) {
                connection.Open();

                using (var tran = connection.BeginTransaction())
                {
                    try
                    {
                        connection.Execute(deleteOrdersProducts, new { id }, tran);
                        var updatedRow = connection.Execute(deleteOrder, new { id }, tran);

                        if(updatedRow != 1)
                        {
                            throw new Exception();
                        }

                        tran.Commit();
                    } catch (Exception e)
                    {
                        tran.Rollback();
                        Console.WriteLine(e.Message);
                        Console.WriteLine(e.StackTrace);
                        throw new Exception("Erreur lors du procéssus de supprésion.");
                    }
                }
            }
        }

        private int GetOrderUserId(int orderId)
        {
            string selectUserIdQuery = """
                select 
                    user_id_fk 
                from order 
                where order_id = @qorderId;
                """;
            int id;
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                id = connection.QuerySingle<int>(selectUserIdQuery, new { orderId });
            }

            return id;
        }

        private Order GetOrder(int orderId)
        {
            string selectOrdersQuery = """
                select 
                	o.order_id,
                    o.user_id_fk,
                    os.order_status_id,
                    os."label",
                    p.product_id,
                    p."name",
                    p.price,
                    p.discount,
                    p.seller,
                    p.sells_score,
                    p.short_desc,
                    op.quantity
                from orders o
                join orders_status os on os.order_status_id = o.order_status_id_fk
                join orders_products op on op.order_id_fk = o.order_id
                join products p on op.product_id_fk = p.product_id
                where o.order_id = @orderId
                """;

            Order order;
            List<Product> products = [];
            Dictionary<int, int> quantities = [];

            using (var connection = new NpgsqlConnection(_connectionString))
            {
                List<Order> orders = connection.Query<Order, Orders_status, Product, int, Order>(selectOrdersQuery, (order, orderStatus, product, quantity) =>
                {
                    if (orderStatus != null)
                    {
                        order.OrderStatus = orderStatus;
                    }

                    if (product != null)
                    {
                        products.Add(product);
                        quantities.Add(product.Product_id, quantity);
                    }

                    return order;
                },
                new { orderId },
                splitOn: "order_status_id,product_id,quantity"
                ).ToList();

                order = orders
                    .GroupBy(o => o.Order_id)
                    .Select(g =>
                    {
                        Order groupedProduct = g.First();
                        groupedProduct.Products = products.Select((product) => new KeyValuePair<Product, int>(product, quantities[product.Product_id])).ToDictionary();
                        return groupedProduct;
                    })
                    .First();
            }

            return order;
        }

        private List<CommandeViewModel> GetViewModels(int userId)
        {
            string selectOrdersQuery = """
                select
                    o.order_id,
                    os."label",
                    sum(p.price * op.quantity) as total_price
                from orders_products op
                join products p on p.product_id = op.product_id_fk
                join orders o on o.order_id = op.order_id_fk
                join orders_status os on os.order_status_id = o.order_status_id_fk
                where o.user_id_fk = @userId
                group by
                    o.order_id,
                    os."label";
                """;

            List<CommandeViewModel> viewModels;

            using (var connection = new NpgsqlConnection(_connectionString))
            {
                viewModels = connection.Query<int, string, decimal, CommandeViewModel>(selectOrdersQuery, (orderId, label, totalPrice) =>
                {
                    return new CommandeViewModel()
                    {
                        OrderId = orderId,
                        Label = label,
                        TotalPrice = totalPrice
                    };
                },
                new { userId },
                splitOn: "label, total_price"
                ).ToList();

                return viewModels;
            }
        }
    }
}
