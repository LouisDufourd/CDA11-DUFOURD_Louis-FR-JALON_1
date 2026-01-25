using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Mon_E_commerce.ViewModels
{
    public class PaiementViewModel
    {
        [Display(Name="Numéro de la carte")]
        [Required(ErrorMessage = "Le numéro de la carte est obligatoire")]
        public string CardNumber { get; set; }
        [Display(Name="CVC")]
        [Required(ErrorMessage = "Le numéro CVC est obligatoire")]
        [StringLength(3, MinimumLength = 3, ErrorMessage = "Le CVC doit avoir 3 chiffre")]
        public string CVC { get; set; }
        [Display(Name= "Titulaire de la carte")]
        [Required(ErrorMessage = "Le titulaire de la carte obligatoire")]
        public string Name { get; set; }
        [Display(Name="Date d'expiration")]
        [Required(ErrorMessage = "La date d'expiration est obligatoire")]
        public string Expiration { get; set; }
    }
}
