using Mon_E_commerce.Models;

namespace Mon_E_commerce.ViewModels
{
    public class CommandeViewModel
    {
        public int OrderId { get; set; }
        public decimal TotalPrice { get; set; }
        public string Label { get; set; }
    }
}
