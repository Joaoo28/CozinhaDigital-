    namespace CozinhaDigital.Models
    {
        public class Utilizador
        {
            public int Id { get; set; }

            public string Nome { get; set; } = string.Empty;

            public string Email { get; set; } = string.Empty;

            public string PasswordHash { get; set; } = string.Empty;

            public string Tipo { get; set; } = "Utilizador";

            public List<Comentario> Comentarios { get; set; } = new List<Comentario>();

            public List<Favorito> Favoritos { get; set; } = new List<Favorito>();

            public List<Avaliacao> Avaliacoes { get; set; } = new List<Avaliacao>();

            public bool Bloqueado { get; set; } = false;

        }
    }