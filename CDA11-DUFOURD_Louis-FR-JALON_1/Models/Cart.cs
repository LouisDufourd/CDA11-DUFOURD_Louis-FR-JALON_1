using System.ComponentModel.DataAnnotations;

namespace Mon_E_commerce.Models
{
    public class Cart
    {
        [Required(ErrorMessage = "Ce champ est obligatoire")]
        public int Cart_id { get; set; }

        public User User { get; set; }

        public Dictionary<Product, int> Products { get; set; }
        
        public DateTime Created_at { get; set; }
    }
}
