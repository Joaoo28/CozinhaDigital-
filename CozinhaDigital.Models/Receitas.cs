
namespace CozinhaDigital.Models
{
    public class Receita
    {
        public int Id { get; set; }

        public string Nome { get; set; } = string.Empty;

        public string Descricao { get; set; } = string.Empty;

        public string ModoPreparacao { get; set; } = string.Empty;

        public string Dificuldade { get; set; } = string.Empty;

        public int DuracaoMinutos { get; set; }

        public int CategoriaId { get; set; }
            
        public string? ImagemUrl { get; set; }

        public int? UtilizadorId { get; set; }

        public Utilizador? Utilizador { get; set; }

        public Categoria? Categoria { get; set; }

        public bool Validada { get; set; } = false;

        public List<ReceitaIngrediente> Ingredientes { get; set; }
            = new List<ReceitaIngrediente>();

        public List<Comentario> Comentarios { get; set; }
            = new List<Comentario>();

        public List<Favorito> Favoritos { get; set; }
            = new List<Favorito>();

        public List<Avaliacao> Avaliacoes { get; set; }
            = new List<Avaliacao>();
    }
}
