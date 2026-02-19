using System.ComponentModel.DataAnnotations;

namespace Mon_E_commerce.ViewModels
{
    public class InscriptionViewModel
    {
        [Display(Name = "Numéro de rue")]
        [Required(ErrorMessage = "Le numéro de rue est obligatoire")]
        [Range(0, 9999999999, ErrorMessage = "Veuillez entrez un nombre valide")]
        public int Street_number { get; set; }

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
        [MinLength(6, ErrorMessage = "Le mot de passe ne peut pas être inferieur à 6 charactères")]
        public string Password { get; set; }

        [Display(Name = "Email")]
        [Required(ErrorMessage = "L'email est obligatoire")]
        [StringLength(100, ErrorMessage = "L'email ne peut pas dépasser 100 charactères")]
        [EmailAddress(ErrorMessage = "Veuillez entrée une addresse email valide")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Le mots de passe de confirmation est obligatoire")]
        [Display(Name = "Confirmer le mots de passe")]
        [StringLength(100, ErrorMessage = "Le mot de passe ne peut pas dépasser 100 charactères")]
        [Compare("Password", ErrorMessage = "Le mots de passe de confirmation ne correspond pas au mots de passe tapé")]
        public string ConfirmMotDePasse { get; set; }

        [Required(ErrorMessage = "Il vous faux accepter le réglement générales sur la protection des données")]
        [Display(Name = "Règlement général sur la protection des données")]
        public bool RGPD { get; set; } = false;
        
        [Required(ErrorMessage = "Il vous faux accepter les conditions générales de ventes")]
        [Display(Name = "Conditions générales de ventes")]
        public bool CGV { get; set; } = false;
    }
}
