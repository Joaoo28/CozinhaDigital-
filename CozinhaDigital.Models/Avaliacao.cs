namespace CozinhaDigital.Models
{
    public class Avaliacao
    {
        public int Id { get; set; }

        public int Classificacao { get; set; }

        public int ReceitaId { get; set; }

        public Receita? Receita { get; set; }

        public int UtilizadorId { get; set; }

        public Utilizador? Utilizador { get; set; }
    }
}