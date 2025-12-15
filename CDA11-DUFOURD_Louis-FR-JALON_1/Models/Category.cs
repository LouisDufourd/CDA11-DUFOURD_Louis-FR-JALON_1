namespace Mon_E_commerce.Models
{
    public class Category
    {
        public int Category_id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public List<Product> products { get; set; }
    }
}
