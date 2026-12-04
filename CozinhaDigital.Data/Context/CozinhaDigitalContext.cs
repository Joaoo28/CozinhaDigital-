
using Microsoft.EntityFrameworkCore;
using CozinhaDigital.Models;

namespace CozinhaDigital.Data.Context
{
    public class CozinhaDigitalContext : DbContext
    {
        public CozinhaDigitalContext(DbContextOptions<CozinhaDigitalContext> options)
            : base(options)
        {
        }

        public DbSet<Receita> Receitas { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Ingrediente> Ingredientes { get; set; }
        public DbSet<ReceitaIngrediente> ReceitasIngredientes { get; set; }
        public DbSet<Comentario> Comentarios { get; set; }
        public DbSet<Utilizador> Utilizadores { get; set; }
        public DbSet<Favorito> Favoritos { get; set; }
        public DbSet<Avaliacao> Avaliacoes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ReceitaIngrediente>()
                .Property(ri => ri.Quantidade)
                .HasPrecision(18, 3);

            modelBuilder.Entity<Categoria>().HasData(
                new Categoria
                {
                    Id = 1,
                    Nome = "Sobremesas",
                    Descricao = "Receitas de sobremesas e doces"
                }
            );

            modelBuilder.Entity<Ingrediente>().HasData(
                new Ingrediente { Id = 1, Nome = "Farinha", UnidadeMedida = "g" },
                new Ingrediente { Id = 2, Nome = "Açúcar", UnidadeMedida = "g" },
                new Ingrediente { Id = 3, Nome = "Ovos", UnidadeMedida = "unidade" },
                new Ingrediente { Id = 4, Nome = "Chocolate", UnidadeMedida = "g" },
                new Ingrediente { Id = 6, Nome = "Laranja", UnidadeMedida = "Unidade" },
                new Ingrediente { Id = 7, Nome = "Limão", UnidadeMedida = "Unidade" },
                new Ingrediente { Id = 8, Nome = "Maçã", UnidadeMedida = "Unidade" },
                new Ingrediente { Id = 9, Nome = "Banana", UnidadeMedida = "Unidade" },
                new Ingrediente { Id = 10, Nome = "Morango", UnidadeMedida = "Grama" },
                new Ingrediente { Id = 11, Nome = "Pera", UnidadeMedida = "Unidade" },
                new Ingrediente { Id = 12, Nome = "Ananás", UnidadeMedida = "Unidade" },
                new Ingrediente { Id = 13, Nome = "Coco ralado", UnidadeMedida = "Grama" },
                new Ingrediente { Id = 14, Nome = "Leite", UnidadeMedida = "Mililitro" },
                new Ingrediente { Id = 15, Nome = "Manteiga", UnidadeMedida = "Grama" },
                new Ingrediente { Id = 16, Nome = "Margarina", UnidadeMedida = "Grama" },
                new Ingrediente { Id = 17, Nome = "Natas", UnidadeMedida = "Mililitro" },
                new Ingrediente { Id = 18, Nome = "Iogurte natural", UnidadeMedida = "Unidade" },
                new Ingrediente { Id = 19, Nome = "Queijo ralado", UnidadeMedida = "Grama" },
                new Ingrediente { Id = 20, Nome = "Queijo creme", UnidadeMedida = "Grama" },
                new Ingrediente { Id = 21, Nome = "Leite condensado", UnidadeMedida = "Grama" },
                new Ingrediente { Id = 22, Nome = "Fermento em pó", UnidadeMedida = "Grama" },
                new Ingrediente { Id = 23, Nome = "Fermento de padeiro", UnidadeMedida = "Grama" },
                new Ingrediente { Id = 24, Nome = "Maizena", UnidadeMedida = "Grama" },
                new Ingrediente { Id = 25, Nome = "Pão ralado", UnidadeMedida = "Grama" },
                new Ingrediente { Id = 26, Nome = "Bolacha Maria", UnidadeMedida = "Grama" },
                new Ingrediente { Id = 27, Nome = "Massa folhada", UnidadeMedida = "Unidade" },
                new Ingrediente { Id = 28, Nome = "Massa quebrada", UnidadeMedida = "Unidade" },
                new Ingrediente { Id = 29, Nome = "Essência de baunilha", UnidadeMedida = "Mililitro" },
                new Ingrediente { Id = 30, Nome = "Sal", UnidadeMedida = "Grama" },
                new Ingrediente { Id = 31, Nome = "Pimenta", UnidadeMedida = "Grama" },
                new Ingrediente { Id = 32, Nome = "Canela", UnidadeMedida = "Grama" },
                new Ingrediente { Id = 33, Nome = "Orégãos", UnidadeMedida = "Grama" },
                new Ingrediente { Id = 34, Nome = "Salsa", UnidadeMedida = "Grama" },
                new Ingrediente { Id = 35, Nome = "Louro", UnidadeMedida = "Folha" },
                new Ingrediente { Id = 36, Nome = "Colorau", UnidadeMedida = "Grama" },
                new Ingrediente { Id = 37, Nome = "Noz-moscada", UnidadeMedida = "Grama" },
                new Ingrediente { Id = 38, Nome = "Cebola", UnidadeMedida = "Unidade" },
                new Ingrediente { Id = 39, Nome = "Alho", UnidadeMedida = "Unidade" },
                new Ingrediente { Id = 40, Nome = "Tomate", UnidadeMedida = "Unidade" },
                new Ingrediente { Id = 41, Nome = "Cenoura", UnidadeMedida = "Unidade" },
                new Ingrediente { Id = 42, Nome = "Batata", UnidadeMedida = "Grama" },
                new Ingrediente { Id = 43, Nome = "Courgette", UnidadeMedida = "Unidade" },
                new Ingrediente { Id = 44, Nome = "Pimento", UnidadeMedida = "Unidade" },
                new Ingrediente { Id = 45, Nome = "Brócolos", UnidadeMedida = "Grama" },
                new Ingrediente { Id = 46, Nome = "Espinafres", UnidadeMedida = "Grama" },
                new Ingrediente { Id = 47, Nome = "Alface", UnidadeMedida = "Unidade" },
                new Ingrediente { Id = 48, Nome = "Frango", UnidadeMedida = "Grama" },
                new Ingrediente { Id = 49, Nome = "Carne de vaca", UnidadeMedida = "Grama" },
                new Ingrediente { Id = 50, Nome = "Carne picada", UnidadeMedida = "Grama" },
                new Ingrediente { Id = 51, Nome = "Carne de porco", UnidadeMedida = "Grama" },
                new Ingrediente { Id = 52, Nome = "Fiambre", UnidadeMedida = "Grama" },
                new Ingrediente { Id = 53, Nome = "Bacon", UnidadeMedida = "Grama" },
                new Ingrediente { Id = 54, Nome = "Atum", UnidadeMedida = "Grama" },
                new Ingrediente { Id = 55, Nome = "Pescada", UnidadeMedida = "Grama" },
                new Ingrediente { Id = 56, Nome = "Salmão", UnidadeMedida = "Grama" },
                new Ingrediente { Id = 57, Nome = "Camarão", UnidadeMedida = "Grama" },
                new Ingrediente { Id = 58, Nome = "Arroz", UnidadeMedida = "Grama" },
                new Ingrediente { Id = 59, Nome = "Massa", UnidadeMedida = "Grama" },
                new Ingrediente { Id = 60, Nome = "Esparguete", UnidadeMedida = "Grama" },
                new Ingrediente { Id = 61, Nome = "Azeite", UnidadeMedida = "Mililitro" },
                new Ingrediente { Id = 62, Nome = "Óleo", UnidadeMedida = "Mililitro" },
                new Ingrediente { Id = 63, Nome = "Vinagre", UnidadeMedida = "Mililitro" },
                new Ingrediente { Id = 64, Nome = "Polpa de tomate", UnidadeMedida = "Grama" },
                new Ingrediente { Id = 65, Nome = "Feijão", UnidadeMedida = "Grama" },
                new Ingrediente { Id = 66, Nome = "Grão-de-bico", UnidadeMedida = "Grama" },
                new Ingrediente { Id = 67, Nome = "Lentilhas", UnidadeMedida = "Grama" },
                new Ingrediente { Id = 68, Nome = "Mel", UnidadeMedida = "Grama" },
                new Ingrediente { Id = 69, Nome = "Açúcar em pó", UnidadeMedida = "Grama" }
            );

            modelBuilder.Entity<Receita>()
                .HasOne(r => r.Categoria)
                .WithMany(c => c.Receitas)
                .HasForeignKey(r => r.CategoriaId);

            modelBuilder.Entity<ReceitaIngrediente>()
                .HasOne(ri => ri.Receita)
                .WithMany(r => r.Ingredientes)
                .HasForeignKey(ri => ri.ReceitaId);

            modelBuilder.Entity<ReceitaIngrediente>()
                .HasOne(ri => ri.Ingrediente)
                .WithMany()
                .HasForeignKey(ri => ri.IngredienteId);

            modelBuilder.Entity<Comentario>()
                .HasOne(c => c.Receita)
                .WithMany(r => r.Comentarios)
                .HasForeignKey(c => c.ReceitaId);

            modelBuilder.Entity<Comentario>()
                .HasOne(c => c.Utilizador)
                .WithMany(u => u.Comentarios)
                .HasForeignKey(c => c.UtilizadorId);

            modelBuilder.Entity<Favorito>()
                .HasOne(f => f.Receita)
                .WithMany(r => r.Favoritos)
                .HasForeignKey(f => f.ReceitaId);

            modelBuilder.Entity<Favorito>()
                .HasOne(f => f.Utilizador)
                .WithMany(u => u.Favoritos)
                .HasForeignKey(f => f.UtilizadorId);

            modelBuilder.Entity<Avaliacao>()
                .HasOne(a => a.Receita)
                .WithMany(r => r.Avaliacoes)
                .HasForeignKey(a => a.ReceitaId);

            modelBuilder.Entity<Avaliacao>()
                .HasOne(a => a.Utilizador)
                .WithMany(u => u.Avaliacoes)
                .HasForeignKey(a => a.UtilizadorId);

            modelBuilder.Entity<Utilizador>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<Avaliacao>()
                .HasCheckConstraint(
                    "CK_Avaliacao_Classificacao",
                    "[Classificacao] >= 1 AND [Classificacao] <= 5"
                );

            modelBuilder.Entity<Favorito>()
                .HasIndex(f => new { f.UtilizadorId, f.ReceitaId })
                .IsUnique();

            modelBuilder.Entity<Avaliacao>()
                .HasIndex(a => new { a.UtilizadorId, a.ReceitaId })
                .IsUnique();

            modelBuilder.Entity<Receita>()
                .HasOne(r => r.Utilizador)
                .WithMany()
                .HasForeignKey(r => r.UtilizadorId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
