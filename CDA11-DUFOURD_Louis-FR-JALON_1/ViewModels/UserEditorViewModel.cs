using System.ComponentModel.DataAnnotations;

namespace Mon_E_commerce.ViewModels
{
    public class UserEditorViewModel
    {
        [Required(ErrorMessage = "Ce champ est obligatoire")]
        public int User_id { get; set; }

        [Display(Name = "Nom")]
        [Required(ErrorMessage = "Le nom est obligatoire")]
        [StringLength(100, ErrorMessage = "Le nom ne peut pas dépasser 100 charactères")]
        public string Name { get; set; }

        [Display(Name = "Prénom")]
        [Required(ErrorMessage = "Le prénom est obligatoire")]
        [StringLength(100, ErrorMessage = "Le prénom ne peut pas dépasser 100 charactères")]
        public string Firstname { get; set; }

        [Display(Name="Administrateur")]
        public bool Admin { get; set; }

        [Required(ErrorMessage = "Ce champ est obligatoire")]
        public int Address_id { get; set; }

        [Display(Name = "Numéro de rue")]
        [Required(ErrorMessage = "Le numéro de rue est obligatoire")]
        [StringLength(10, ErrorMessage = "Le numéro de la rue ne peut pas dépasser 10 charactères")]
        public string Street_number { get; set; }

        [Display(Name = "Nom de rue")]
        [Required(ErrorMessage = "Le nom de rue est obligatoire")]
        [StringLength(200, ErrorMessage = "Le nom de la rue ne peut pas dépasser 200 charactères")]
        public string Street_name { get; set; }

        [Display(Name = "Ville")]
        [Required(ErrorMessage = "La ville est obligatoire")]
        [StringLength(100, ErrorMessage = "Le nom de la ville ne peut pas dépasser 100 charactères")]
        public string City { get; set; }

        [Display(Name = "Code postal")]
        [Required(ErrorMessage = "Le code postal est obligatoire")]
        [StringLength(20, ErrorMessage = "Le code postal ne peut dépasser 20 charactères")]
        public string Postcode { get; set; }

        [Display(Name = "Pays")]
        [Required(ErrorMessage = "Le pays est obligatoire")]
        [StringLength(100, ErrorMessage = "Le pays ne peut pas dépasser 100 charactères")]
        public string Country { get; set; }


    }
}
