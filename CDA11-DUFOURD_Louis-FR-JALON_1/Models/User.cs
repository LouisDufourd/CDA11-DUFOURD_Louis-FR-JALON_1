using System.ComponentModel.DataAnnotations;

namespace Mon_E_commerce.Models
{
    public class User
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

        [Display(Name = "Mots de passe")]
        [Required(ErrorMessage = "Le mots de passe est obligatoire")]
        [StringLength(100, ErrorMessage = "Le mot de passe ne peut pas dépasser 100 charactères")]
        public string Password { get; set; }

        [Display(Name = "Email")]
        [Required(ErrorMessage = "L'email est obligatoire")]
        [StringLength(100, ErrorMessage = "L'email ne peut pas dépasser 100 charactères")]
        [EmailAddress(ErrorMessage = "Veuillez entrée une addresse email valide")]
        public string Email { get; set; }

        public DateTime Created_at { get; set; }

        public bool Admin { get; set; }
        public bool Email_Verified { get; set; }

        [Required(ErrorMessage = "Ce champ est obligatoire")]
        public Address Address { get; set; }

        public Cart? Cart { get; set; }
    }
}
