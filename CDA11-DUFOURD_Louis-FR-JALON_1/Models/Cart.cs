namespace Mon_E_commerce.Models
{
    public class Cart
    {
        public int Cart_id { get; set; }
        public Orders_status Orders_status { get; set; }
        public DateTime Created_at { get; set; }
    }
}
