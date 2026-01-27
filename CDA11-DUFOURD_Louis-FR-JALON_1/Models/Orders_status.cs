using System.ComponentModel.DataAnnotations;

namespace Mon_E_commerce.Models
{
    public class Orders_status
    {
        [Required(ErrorMessage = "Ce champ est obligatoire")]
        public int Orders_status_id { get; set; }

        [Required(ErrorMessage = "Ce champ est obligatoire")]
        [StringLength(100, ErrorMessage = "Le label du status de la commande ne peut pas dépasser 100 charactères")]
        public string Label { get; set; }
    }
}
