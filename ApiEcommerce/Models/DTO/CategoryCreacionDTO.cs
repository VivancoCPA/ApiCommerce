using System.ComponentModel.DataAnnotations;

namespace ApiEcommerce.Models.DTO
{
    public class CategoryCreacionDTO
    {
        [Required(ErrorMessage = "El nombre es obligatorio")]
        [MaxLength(50,ErrorMessage ="No puede tener mas de {0} catacteres.")]
        [MinLength(3,ErrorMessage ="No puede tener menos de {0} catacteres.")]
        public string Name { get; set; } = string.Empty;
        
        

    }
}
