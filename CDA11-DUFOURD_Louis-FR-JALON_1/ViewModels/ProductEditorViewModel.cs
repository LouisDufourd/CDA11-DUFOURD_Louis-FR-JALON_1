using Microsoft.AspNetCore.Mvc.Rendering;
using Mon_E_commerce.Models;
using System.ComponentModel.DataAnnotations;

namespace Mon_E_commerce.ViewModels
{
    public class ProductEditorViewModel
    {
        [Required(ErrorMessage = "Ce champ est obligatoire")]
        public int Product_id { get; set; }

        [Required(ErrorMessage = "Ce champ est obligatoire")]
        [StringLength(255, ErrorMessage = "Le nom du produit ne peut pas dépasser 255 charactères")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Ce champ est obligatoire")]
        [StringLength(250, ErrorMessage = "La courte description ne peut pas dépasser 250 charactères")]
        public string Short_desc { get; set; }

        [Required(ErrorMessage = "Ce champ est obligatoire")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Ce champ est obligatoire")]
        [Range(0.00, 100.00, ErrorMessage = "Une réduction ne peut pas être supérieur à 100 ou inférieur à 0")]
        public decimal Discount { get; set; }

        [Required(ErrorMessage = "Ce champ est obligatoire")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Ce champ est obligatoire")]
        public int Sells_score { get; set; }

        [Required(ErrorMessage = "Ce champ est obligatoire")]
        public int Quantity { get; set; }

        public List<SelectListItem> Categories { get; set; } = [];
        public List<Image> Images { get; set; } = [];

        public string Action { get; set; }

        public ProductEditorViewModel(string action)
        {
            Action = action;
        }

        public ProductEditorViewModel()
        {
        }
    }
}
