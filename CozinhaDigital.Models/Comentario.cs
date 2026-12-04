namespace CozinhaDigital.Models
{
    public class Comentario
    {
        public int Id { get; set; }

        public string Texto { get; set; } = string.Empty;

        public DateTime DataCriacao { get; set; } = DateTime.Now;

        public int ReceitaId { get; set; }

        public Receita? Receita { get; set; }

        public int UtilizadorId { get; set; }

        public Utilizador? Utilizador { get; set; }
    }
}