using Mon_E_commerce.Models;
using System.ComponentModel.DataAnnotations;

namespace Mon_E_commerce.ViewModels
{
    public class InscriptionViewModel
    {
        public User User { get; set; }
        public string ConfirmMotDePasse { get; set; }
    }
}
