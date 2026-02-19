namespace Mon_E_commerce.Models
{
    public class Order
    {
        public int Order_id { get; set; }
        public int User_id_fk { get; set; }
        public OrdersStatus OrderStatus { get; set; }
        public decimal Total { get; set; }
        public Dictionary<Product, int> Products { get; set; } = [];
    }
}
