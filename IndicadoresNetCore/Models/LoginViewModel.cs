using System.ComponentModel.DataAnnotations;

namespace IndicadoresNetCore.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "¡El usuario es requerido!")]
        public string? UserName { get; set; }
        [Required(ErrorMessage = "¡La contraseña es requerida!")]
        public string? Password { get; set; }
    }
}
