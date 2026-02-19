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
        [Display(Name="Nom du produit")]
        [StringLength(255, ErrorMessage = "Le nom du produit ne peut pas dépasser 255 charactères")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Ce champ est obligatoire")]
        [Display(Name = "Description courte du produit (250 charactères)")]
        [StringLength(250, ErrorMessage = "La courte description ne peut pas dépasser 250 charactères")]
        public string Short_desc { get; set; }

        [Required(ErrorMessage = "Ce champ est obligatoire")]
        [Display(Name = "Description")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Ce champ est obligatoire")]
        [Range(0.00, 100.00, ErrorMessage = "Une réduction ne peut pas être supérieur à 100 ou inférieur à 0")]
        [Display(Name = "Réduction")]
        public decimal Discount { get; set; }

        [Required(ErrorMessage = "Ce champ est obligatoire")]
        [Display(Name = "Prix")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Ce champ est obligatoire")]
        [Display(Name = "Score de vente")]
        public int Sells_score { get; set; }

        [Required(ErrorMessage = "Ce champ est obligatoire")]
        [Display(Name = "Quantité")]
        public int Quantity { get; set; }

        [Display(Name = "Catégories")]
        public List<int> Categories { get; set; }

        public List<SelectListItem> SelectListItemsCategories { get; set; }

        [Display(Name = "Images")]
        public List<IFormFile> Images { get; set; } = [];

        public string Action { get; set; }

        public string? Seller { get; set; }

        public ProductEditorViewModel(string action)
        {
            Action = action;
        }

        public ProductEditorViewModel()
        {
            SelectListItemsCategories = new();
        }
    }
}
