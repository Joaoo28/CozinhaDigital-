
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
                new Ingrediente
                {
                    Id = 1,
                    Nome = "Farinha",
                    UnidadeMedida = "g"
                },
                new Ingrediente
                {
                    Id = 2,
                    Nome = "Açúcar",
                    UnidadeMedida = "g"
                },
                new Ingrediente
                {
                    Id = 3,
                    Nome = "Ovos",
                    UnidadeMedida = "unidade"
                },
                new Ingrediente
                {
                    Id = 4,
                    Nome = "Chocolate",
                    UnidadeMedida = "g"
                }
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
                .HasCheckConstraint("CK_Avaliacao_Classificacao",
                    "[Classificacao] >= 1 AND [Classificacao] <= 5");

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
