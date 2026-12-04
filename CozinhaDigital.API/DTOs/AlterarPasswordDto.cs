
using System.ComponentModel.DataAnnotations;

namespace CozinhaDigital.API.DTOs
{
    public class AlterarPasswordDto
    {
        [Required]
        public string PasswordAtual { get; set; } = string.Empty;

        [Required]
        [StringLength(100, MinimumLength = 8)]
        public string NovaPassword { get; set; } = string.Empty;
    }
}
