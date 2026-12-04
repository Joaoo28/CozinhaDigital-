
using System.ComponentModel.DataAnnotations;

namespace CozinhaDigital.API.DTOs
{
    public class CriarAvaliacaoDto
    {
        [Range(1, 5, ErrorMessage = "A classificação deve estar entre 1 e 5.")]
        public int Classificacao { get; set; }
    }
}
