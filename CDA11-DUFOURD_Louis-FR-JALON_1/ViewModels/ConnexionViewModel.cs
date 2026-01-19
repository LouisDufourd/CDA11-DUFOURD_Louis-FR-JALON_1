using Mon_E_commerce.Models;
using System.ComponentModel.DataAnnotations;

namespace Mon_E_commerce.ViewModels
{
    public class ConnexionViewModel
    {
        [Display(Name = "Mots de passe")]
        [Required(ErrorMessage = "Le mots de passe est obligatoire")]
        [StringLength(100, ErrorMessage = "Le mot de passe ne peut pas dépasser 100 charactères")]
        public string Password { get; set; }

        [Display(Name = "Email")]
        [Required(ErrorMessage = "L'email est obligatoire")]
        [StringLength(100, ErrorMessage = "L'email ne peut pas dépasser 100 charactères")]
        [EmailAddress(ErrorMessage = "Veuillez entrée une addresse email valide")]
        public string Email { get; set; }
    }
}
