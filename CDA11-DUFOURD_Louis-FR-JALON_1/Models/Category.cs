using System.ComponentModel.DataAnnotations;

namespace Mon_E_commerce.Models
{
    public class Category
    {
        [Required(ErrorMessage = "Ce champ est obligatoire")]
        public int Category_id { get; set; }

        [Display(Name = "Nom de la catégorie")]
        [Required(ErrorMessage = "Ce champ est obligatoire")]
        [StringLength(100, ErrorMessage = "Le nom de la catégorie ne peut pas dépasser 100 charactères")]
        public string Name { get; set; }

        [Display(Name = "Description de la catégorie")]
        [Required(ErrorMessage = "Ce champ est obligatoire")]
        public string Description { get; set; }


        public List<Product> products { get; set; }
    }
}
