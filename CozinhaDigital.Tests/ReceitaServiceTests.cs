
using CozinhaDigital.Data.Context;
using CozinhaDigital.Data.Repositories;
using CozinhaDigital.Models;
using CozinhaDigital.Services.Implementations;
using Microsoft.EntityFrameworkCore;

namespace CozinhaDigital.Tests
{
    public class ReceitaServiceTests
    {
        private static CozinhaDigitalContext CriarContexto()
        {
            var options = new DbContextOptionsBuilder<CozinhaDigitalContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new CozinhaDigitalContext(options);
        }

        [Fact]
        public async Task CreateAsync_DeveAssociarReceitaAoUtilizador()
        {
            await using var context = CriarContexto();
            await context.Database.EnsureCreatedAsync();

            var repository = new ReceitaRepository(context);
            var service = new ReceitaService(repository);

            var receita = new Receita
            {
                Nome = "Bolo de chocolate",
                Descricao = "Bolo simples",
                ModoPreparacao = "Misturar os ingredientes",
                Dificuldade = "Fácil",
                DuracaoMinutos = 40,
                CategoriaId = 1
            };

            var resultado = await service.CreateAsync(receita, 5);

            Assert.Equal(5, resultado.UtilizadorId);
            Assert.True(resultado.Id > 0);
        }

        [Fact]
        public async Task CreateAsync_DeveCriarReceitaPorValidar()
        {
            await using var context = CriarContexto();
            await context.Database.EnsureCreatedAsync();

            var repository = new ReceitaRepository(context);
            var service = new ReceitaService(repository);

            var receita = new Receita
            {
                Nome = "Bolo de chocolate",
                CategoriaId = 1,
                Validada = true
            };

            var resultado = await service.CreateAsync(receita, 5);

            Assert.False(resultado.Validada);
        }

        [Fact]
        public async Task ValidarAsync_DeveAprovarReceitaExistente()
        {
            await using var context = CriarContexto();
            await context.Database.EnsureCreatedAsync();

            var receita = new Receita
            {
                Nome = "Bolo de chocolate",
                CategoriaId = 1,
                Validada = false
            };

            context.Receitas.Add(receita);
            await context.SaveChangesAsync();

            var repository = new ReceitaRepository(context);
            var service = new ReceitaService(repository);

            var resultado = await service.ValidarAsync(receita.Id);

            Assert.True(resultado);

            var receitaGuardada = await context.Receitas
                .FindAsync(receita.Id);

            Assert.NotNull(receitaGuardada);
            Assert.True(receitaGuardada.Validada);
        }

        [Fact]
        public async Task ValidarAsync_DeveRetornarFalseParaReceitaInexistente()
        {
            await using var context = CriarContexto();
            await context.Database.EnsureCreatedAsync();

            var repository = new ReceitaRepository(context);
            var service = new ReceitaService(repository);

            var resultado = await service.ValidarAsync(999);

            Assert.False(resultado);
        }
    }
}
