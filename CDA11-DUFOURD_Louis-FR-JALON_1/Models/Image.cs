using System.ComponentModel.DataAnnotations;

namespace Mon_E_commerce.Models
{
    public class Image
    {
        [Required(ErrorMessage = "Ce champ est obligatoire")]
        public int Image_id { get; set; }

        [Required(ErrorMessage = "Ce champ est obligatoire")]
        [StringLength(100, ErrorMessage = "L'url de l'image ne peut pas dépasser 100 charactères")]
        public string Url { get; set; }

        [Required(ErrorMessage = "Ce champ est obligatoire")]
        [StringLength(100, ErrorMessage = "Le titre de l'image ne peut pas dépasser 100 charactères")]
        public string Alt { get; set; }
        
        public DateTime Created_at { get; set; }

        public int Product_id_fk { get; set; }
    }
}
