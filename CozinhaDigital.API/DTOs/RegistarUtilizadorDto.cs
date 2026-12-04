using System.ComponentModel.DataAnnotations;

namespace CozinhaDigital.API.DTOs
{
    public class RegistarUtilizadorDto
    {
        [Required]
        public string Nome { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MinLength(8)]
        public string Password { get; set; } = string.Empty;
    }
}