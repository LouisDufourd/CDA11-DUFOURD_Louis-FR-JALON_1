using Mon_E_commerce.Models;

namespace Mon_E_commerce.ViewModels
{
    public class ProduitViewModel
    {
        public Product Product { get; set; }

        public User? User { get; set; }

        public DateOnly? DeliveryDate { get; set; }

        public decimal ReducedPrice { get; set; }
    }
}
