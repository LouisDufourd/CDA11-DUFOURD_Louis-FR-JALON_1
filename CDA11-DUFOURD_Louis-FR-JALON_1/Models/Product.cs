using System.ComponentModel.DataAnnotations;

namespace Mon_E_commerce.Models
{
    public class Product
    {
        [Required(ErrorMessage = "Ce champ est obligatoire")]
        public int Product_id { get; set; }

        [Required(ErrorMessage = "Ce champ est obligatoire")]
        [StringLength(100, ErrorMessage = "Le nom du vendeur ne peut pas dépasser 100 charactères")]
        public string Seller { get; set; }

        [Required(ErrorMessage = "Ce champ est obligatoire")]
        [StringLength(255, ErrorMessage = "Le nom du produit ne peut pas dépasser 255 charactères")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Ce champ est obligatoire")]
        [StringLength(100, ErrorMessage = "La courte description ne peut pas dépasser 250 charactères")]
        public string Short_desc { get; set; }

        [Required(ErrorMessage = "Ce champ est obligatoire")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Ce champ est obligatoire")]
        public decimal Discount { get; set; }

        [Required(ErrorMessage = "Ce champ est obligatoire")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Ce champ est obligatoire")]
        public int Sells_score { get; set; }

        [Required(ErrorMessage = "Ce champ est obligatoire")]
        public int Quantity { get; set; }

        public DateTime Created_at { get; set; }

        public List<Category> Categories { get; set; } = [];
        public List<Image> Images { get; set; } = [];
    }
}
