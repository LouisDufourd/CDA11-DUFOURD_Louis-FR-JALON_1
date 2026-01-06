namespace Mon_E_commerce.Models
{
    public class Product
    {
        public int Product_id { get; set; }
        public string Seller { get; set; }
        public string Name { get; set; }
        public string Short_desc { get; set; }
        public string Description { get; set; }
        public decimal Discount { get; set; }
        public decimal Price { get; set; }
        public int Sells_score { get; set; }
        public int Quantity { get; set; }
        public DateTime Created_at { get; set; }

        public List<Category> Categories { get; set; } = [];
        public List<Image> Images { get; set; } = [];
    }
}
