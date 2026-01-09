using System.ComponentModel.DataAnnotations;

namespace Mon_E_commerce.Models
{
    public class Address
    {
        [Required(ErrorMessage = "Ce champ est obligatoire")]
        public int Address_id { get; set; }

        [Required(ErrorMessage = "Ce champ est obligatoire")]
        [StringLength(10, ErrorMessage = "Le numéro de la rue ne peut pas dépasser 10 charactères")]
        public string Street_number { get; set; }
        
        [Required(ErrorMessage = "Ce champ est obligatoire")]
        [StringLength(200, ErrorMessage = "Le nom de la rue ne peut pas dépasser 200 charactères")]
        public string Street_name { get; set; }
        
        [Required(ErrorMessage = "Ce champ est obligatoire")]
        [StringLength(100, ErrorMessage = "Le nom de la ville ne peut pas dépasser 100 charactères")]
        public string City { get; set; }
       
        [Required(ErrorMessage = "Ce champ est obligatoire")]
        [StringLength(20, ErrorMessage = "Le code postal ne peut dépasser 20 charactères")]
        public string Postcode { get; set; }
        
        [Required(ErrorMessage = "Ce champ est obligatoire")]
        [StringLength(100, ErrorMessage = "Le pays ne peut pas dépasser 100 charactères")]
        public string Country { get; set; }

        public DateTime Created_at { get; set; }
    }
}
