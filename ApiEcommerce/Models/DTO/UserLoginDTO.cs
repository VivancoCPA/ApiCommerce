using System.ComponentModel.DataAnnotations;

namespace ApiEcommerce.Models.DTO
{
    public class UserLoginDTO
    {
        [Required(ErrorMessage = "El campo username es requerido")]
        public string? Username { get; set; }
        [Required(ErrorMessage = "El campo password es requerido")]
        public string? Password { get; set; }
    }
}
