
using System.ComponentModel.DataAnnotations;

namespace CozinhaDigital.API.DTOs
{
    public class CriarComentarioDto
    {
        [Required]
        [StringLength(2000, MinimumLength = 1)]
        public string Texto { get; set; } = string.Empty;
    }
}
