namespace Mon_E_commerce.Models
{
    public class Order
    {
        public int Order_id { get; set; }
        public int User_id_fk { get; set; }
        public Orders_status OrderStatus { get; set; }
        public Dictionary<Product, int> Products { get; set; } = [];
    }
}
