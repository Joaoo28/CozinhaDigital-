
using CozinhaDigital.Data.Context;
using CozinhaDigital.Models;
using Microsoft.EntityFrameworkCore;

namespace CozinhaDigital.Data.Repositories
{
    public class AvaliacaoRepository
    {
        private readonly CozinhaDigitalContext _context;

        public AvaliacaoRepository(CozinhaDigitalContext context)
        {
            _context = context;
        }

        public async Task<List<Avaliacao>> GetByReceitaIdAsync(
            int receitaId)
        {
            return await _context.Avaliacoes
                .AsNoTracking()
                .Where(a => a.ReceitaId == receitaId &&
                            a.Receita != null &&
                            a.Receita.Validada)
                .Include(a => a.Utilizador)
                .OrderByDescending(a => a.Id)
                .ToListAsync();
        }

        public async Task<Avaliacao?> CreateAsync(
            int receitaId,
            int utilizadorId,
            int classificacao)
        {
            if (classificacao < 1 || classificacao > 5)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(classificacao),
                    "A classificação deve estar entre 1 e 5.");
            }

            var receitaExiste = await _context.Receitas
                .AnyAsync(r => r.Id == receitaId && r.Validada);

            if (!receitaExiste)
            {
                return null;
            }

            var avaliacaoExistente = await _context.Avaliacoes
                .AnyAsync(a =>
                    a.ReceitaId == receitaId &&
                    a.UtilizadorId == utilizadorId);

            if (avaliacaoExistente)
            {
                throw new InvalidOperationException(
                    "Já classificaste esta receita.");
            }

            var avaliacao = new Avaliacao
            {
                ReceitaId = receitaId,
                UtilizadorId = utilizadorId,
                Classificacao = classificacao
            };

            _context.Avaliacoes.Add(avaliacao);

            await _context.SaveChangesAsync();

            return avaliacao;
        }
    }
}
