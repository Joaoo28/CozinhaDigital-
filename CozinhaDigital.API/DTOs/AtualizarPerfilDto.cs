
using System.ComponentModel.DataAnnotations;

namespace CozinhaDigital.API.DTOs
{
    public class AtualizarPerfilDto
    {
        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string Nome { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(254)]
        public string Email { get; set; } = string.Empty;
    }
}
