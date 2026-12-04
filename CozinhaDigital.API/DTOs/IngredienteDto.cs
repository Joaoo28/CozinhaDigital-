
using System.ComponentModel.DataAnnotations;

namespace CozinhaDigital.API.DTOs
{
    public class IngredienteDto
    {
        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string Nome { get; set; } = string.Empty;

        [Required]
        [StringLength(20, MinimumLength = 1)]
        public string UnidadeMedida { get; set; } = string.Empty;
    }
}
